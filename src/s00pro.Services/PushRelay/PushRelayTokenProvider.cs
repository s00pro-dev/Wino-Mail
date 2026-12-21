#nullable enable
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Serilog;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Exceptions;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.PushRelay;

namespace s00pro.Services.PushRelay;

/// <summary>
/// Gets relay tokens from the s00pro Mail API and caches them until <see cref="PushRelayDefaults.TokenRenewalMargin"/>
/// before they expire. Concurrent callers share one API call. Tokens, credentials and attestations are never logged.
/// </summary>
/// <remarks>
/// Device first: the install registers itself as an attested device and uses its credential.
/// Desktop always uses the device credential, proven by its bound key. See <see cref="IPushRelayTokenProvider"/>.
/// </remarks>
public sealed class PushRelayTokenProvider : IPushRelayTokenProvider
{
    private static readonly TimeSpan FetchTimeout = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan DevicePathRetryDelay = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan DevicePathRetryCeiling = TimeSpan.FromHours(24);
    private static readonly TimeSpan LinkRetryDelay = TimeSpan.FromHours(6);
    private const int CredentialFailuresBeforeReRegistration = 3;
    private static readonly TimeSpan CredentialFailureWindow = TimeSpan.FromHours(1);
    private static readonly TimeSpan ReRegistrationInterval = TimeSpan.FromHours(24);

    private readonly IPushRelayDeviceCredentialStore? _credentials;
    private readonly IDeviceAttestationProvider? _attestation;
    private readonly IPushRelayDeviceInfo? _deviceInfo;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger _logger = Log.ForContext<PushRelayTokenProvider>();
    private readonly object _gate = new();
    private readonly SemaphoreSlim _deviceLock = new(1, 1);
    private PushRelayAccessToken? _cached;
    private Task<PushRelayAccessToken>? _pending;
    private int _generation;
    private int? _mailboxLimit;
    private PushRelayDeviceCredential? _credential;
    private bool _credentialLoaded;
    private DateTimeOffset? _devicePathUnavailableUntil;
    private bool _boundKeyUpgradeAttempted;
    private int _devicePathFailures;
    private int _credentialFailures;
    private DateTimeOffset? _firstCredentialFailure;
    private DateTimeOffset? _lastReRegistration;

    public PushRelayTokenProvider(TimeProvider? timeProvider = null)
    {
        _credentials = null;
        _attestation = null;
        _deviceInfo = null;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public int? MailboxLimit { get { lock (_gate) return _mailboxLimit; } }

    public Task<PushRelayAccessToken> GetTokenAsync(CancellationToken cancellationToken = default)
    {
        Task<PushRelayAccessToken> pending;
        lock (_gate)
        {
            if (_cached is { } cached && _timeProvider.GetUtcNow() < cached.ExpiresUtc - PushRelayDefaults.TokenRenewalMargin)
                return Task.FromResult(cached);

            // One shared call for every waiter; a single caller's cancellation must not fail the others.
            pending = _pending ??= FetchAsync(_generation);
        }

        return pending.WaitAsync(cancellationToken);
    }

    public void Invalidate()
    {
        lock (_gate)
        {
            _cached = null;
            _pending = null;
            _generation++;
        }
    }

    public async Task<bool> RequiresSignInAsync(CancellationToken cancellationToken = default)
    {
        if (await GetDeviceCredentialAsync(cancellationToken).ConfigureAwait(false) is not null)
            return false;

        // Desktop never needs a s00pro Account: a missing credential (API device cap, unreachable API) is retried with backoff.
        if (IsDesktop)
            return false;

        return await CaptureSessionAsync(cancellationToken).ConfigureAwait(false) is null;
    }

    /// <summary>Windows and macOS register with a bound key (or without attestation) and must work without a s00pro Account.</summary>
    private bool IsDesktop => _deviceInfo?.Describe().Platform is PushRelayPlatforms.Windows or PushRelayPlatforms.MacOS;

    public async Task<PushRelayDeviceCredential?> GetDeviceCredentialAsync(CancellationToken cancellationToken = default)
    {
        if (_credentials is null)
            return null;

        await _deviceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!_credentialLoaded)
            {
                try { _credential = await _credentials.LoadAsync(cancellationToken).ConfigureAwait(false); }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.Warning(ex, "The relay device credential could not be read.");
                }
                _credentialLoaded = true;
            }

            if (_credential is { } existing && NeedsBoundKeyUpgrade(existing))
                await UpgradeToBoundKeyAsync(existing, cancellationToken).ConfigureAwait(false);

            if (_credential is not null)
                return _credential;

            if (_devicePathUnavailableUntil is { } until && _timeProvider.GetUtcNow() < until)
                return null;

            _credential = await RegisterDeviceAsync(cancellationToken).ConfigureAwait(false);
            return _credential;
        }
        finally
        {
            _deviceLock.Release();
        }
    }

    public async Task<bool> LinkDeviceAsync(CancellationToken cancellationToken = default)
    {
        // s00pro Account services removed; device linking via account session is unavailable.
        return false;
    }

    public async Task UnlinkDeviceAsync(CancellationToken cancellationToken = default)
    {
        var credential = await GetDeviceCredentialAsync(cancellationToken).ConfigureAwait(false);
        if (credential is null || credential.Linkeds00proUserId is null)
        {
            Invalidate();
            return;
        }

        await StoreCredentialAsync(credential with { Linkeds00proUserId = null }, cancellationToken).ConfigureAwait(false);
        Invalidate();
    }

    public async Task ForgetDeviceAsync(CancellationToken cancellationToken = default)
    {
        await _deviceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _credential = null;
            _credentialLoaded = true;
            if (_credentials is not null)
            {
                try { await _credentials.DeleteAsync(cancellationToken).ConfigureAwait(false); }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _logger.Warning(ex, "The relay device credential could not be deleted.");
                }
            }
        }
        finally
        {
            _deviceLock.Release();
        }

        Invalidate();
    }

    private async Task StoreCredentialAsync(PushRelayDeviceCredential credential, CancellationToken cancellationToken)
    {
        await _deviceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _credential = credential;
            _credentialLoaded = true;
            if (_credentials is not null)
                await _credentials.SaveAsync(credential, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _deviceLock.Release();
        }
    }

    private bool NeedsBoundKeyUpgrade(PushRelayDeviceCredential credential)
        => !_boundKeyUpgradeAttempted && IsDesktop && credential.AttestationKind == DeviceAttestationKind.None
            && _attestation is { Kind: DeviceAttestationKind.BoundKey, IsSupported: true };

    /// <summary>
    /// Replaces a desktop credential registered before bound keys with a bound-key device, once per run. The new device
    /// registers first, so a failure (key store, API) keeps the old credential working. Runs under <see cref="_deviceLock"/>.
    /// </summary>
    private async Task UpgradeToBoundKeyAsync(PushRelayDeviceCredential existing, CancellationToken cancellationToken)
    {
        _boundKeyUpgradeAttempted = true;

        PushRelayDeviceCredential? replacement;
        try
        {
            replacement = await RegisterDeviceAsync(cancellationToken, upgrading: true).ConfigureAwait(false);
        }
        catch (PushRelayApiException ex)
        {
            _logger.Information("The relay device keeps its unbound credential; the bound-key registration failed ({Code}).", ex.Code);
            return;
        }

        if (replacement is null)
            return;

        _credential = replacement;
        Invalidate();
        _logger.Information("Relay device {OldDeviceId} replaced by bound-key device {DeviceId}.", existing.DeviceId, replacement.DeviceId);
    }

    /// <summary>
    /// Registers this install with the API: challenge, platform attestation, registration. Runs under <see cref="_deviceLock"/>.
    /// While <paramref name="upgrading"/>, only a bound-key registration counts and nothing marks the device path unavailable.
    /// </summary>
    private async Task<PushRelayDeviceCredential?> RegisterDeviceAsync(CancellationToken cancellationToken, bool upgrading = false)
    {
        if (_deviceInfo is null)
            return null;

        var platform = _deviceInfo.Describe().Platform;
        var mustAttest = platform is not (PushRelayPlatforms.Windows or PushRelayPlatforms.MacOS);
        var attestation = _attestation;

        if (mustAttest && (attestation is null || attestation.Kind == DeviceAttestationKind.None || !attestation.IsSupported))
        {
            // Simulator, an Android build the Play Store does not know, or no provider: the user path is the fallback.
            MarkDevicePathUnavailable("attestation unavailable");
            return null;
        }

        // s00pro Account services have been removed; relay device registration via the API is unavailable.
        // Device credential path operates without server registration.
        _logger.Information("Relay device registration is unavailable without s00pro Account services.");
        return null;
    }

    private void MarkDevicePathUnavailable(string? reason)
    {
        var delay = TimeSpan.FromTicks(Math.Min(DevicePathRetryCeiling.Ticks, DevicePathRetryDelay.Ticks << Math.Min(_devicePathFailures, 8)));
        _devicePathFailures++;
        _devicePathUnavailableUntil = _timeProvider.GetUtcNow() + delay;
        _logger.Information("Relay device path unavailable ({Reason}); next attempt after {Delay}.", reason, delay);
    }

    private static bool RequiresAssertion(PushRelayDeviceCredential credential)
        => credential.AttestationKind is DeviceAttestationKind.AppAttest or DeviceAttestationKind.BoundKey;

    private static string ToApiKind(DeviceAttestationKind kind) => kind switch
    {
        DeviceAttestationKind.AppAttest => RelayDeviceAttestationKinds.AppAttest,
        DeviceAttestationKind.PlayIntegrity => RelayDeviceAttestationKinds.PlayIntegrity,
        DeviceAttestationKind.BoundKey => RelayDeviceAttestationKinds.BoundKey,
        _ => RelayDeviceAttestationKinds.None
    };

    /// <summary>
    /// App Attest and bound-key devices prove possession on every credential call: a fresh API nonce and an assertion
    /// (App Attest) or ECDSA signature (bound key) whose client data is "{deviceId}|{nonce}", hashed with SHA-256 by the
    /// provider. Other devices send nothing.
    /// </summary>
    private async Task<RelayDeviceAssertion?> CreateAssertionAsync(PushRelayDeviceCredential credential, CancellationToken cancellationToken)
        => null;

    /// <summary>The signed-in session the API still accepts; a dead session counts as none, so the device path is used.</summary>
    private async Task<object?> CaptureSessionAsync(CancellationToken cancellationToken)
        => null;

    private async Task<PushRelayAccessToken> FetchAsync(int generation)
    {
        await Task.Yield();
        try
        {
            using var timeout = new CancellationTokenSource(FetchTimeout);
            var token = await FetchCoreAsync(timeout.Token).ConfigureAwait(false);
            lock (_gate)
            {
                if (generation == _generation)
                {
                    _cached = token;
                    if (token.MailboxLimit is { } limit)
                        _mailboxLimit = limit;
                }
            }

            return token;
        }
        catch (OperationCanceledException ex)
        {
            throw new PushRelayApiException(new PushRelayProblem(PushRelayErrorCodes.ServiceUnavailable, 0, Detail: "Relay token request timed out."), ex);
        }
        finally
        {
            lock (_gate)
            {
                if (generation == _generation)
                    _pending = null;
            }
        }
    }

    private async Task<PushRelayAccessToken> FetchCoreAsync(CancellationToken cancellationToken)
    {
        // s00pro Account services removed; no token endpoint available.
        throw new PushRelayApiException(new PushRelayProblem(PushRelayErrorCodes.ServiceUnavailable, 0, Detail: "Relay token service unavailable without s00pro Account."));
    }

    private static PushRelayAccessToken ToToken(RelayTokenDto result)
        => new(result.Token, result.ExpiresUtc, ResolveBaseUri(result.RelayUrl), ReadMailboxLimit(result.Token));

    private const string ApiCredentialRejected = "INVALID_CREDENTIALS";

    /// <summary>Only the API's explicit device codes; a bare HTTP status can come from a proxy or the s00pro Account session.</summary>
    private static bool IsDeviceGone(string? errorCode)
        => errorCode is RelayDeviceErrorCodes.DeviceRevoked or RelayDeviceErrorCodes.DeviceNotFound;

    /// <summary>
    /// Replaces a credential the API keeps refusing: immediately when its key is missing, otherwise after
    /// <see cref="CredentialFailuresBeforeReRegistration"/> refusals spread over <see cref="CredentialFailureWindow"/>.
    /// At most once per <see cref="ReRegistrationInterval"/>, so a broken key store cannot turn into a registration loop.
    /// </summary>
    private async Task<bool> TryReRegisterAsync(PushRelayDeviceCredential credential, string reason, bool force, CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        if (!force)
        {
            _firstCredentialFailure ??= now;
            if (++_credentialFailures < CredentialFailuresBeforeReRegistration || now - _firstCredentialFailure < CredentialFailureWindow)
                return false;
        }

        if (_lastReRegistration is { } last && now - last < ReRegistrationInterval)
            return false;

        _lastReRegistration = now;
        _credentialFailures = 0;
        _firstCredentialFailure = null;
        _logger.Warning("The relay device credential keeps failing ({Reason}); registering this install again.", reason);
        await ForgetDeviceAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private PushRelayApiException MapFailure(string? errorCode, bool devicePath)
    {
        // RELAY_UNAVAILABLE (no signing key), an unreachable API and anything unexpected are retried with backoff.
        _logger.Warning("Relay token request ({Path}) failed with error code {ErrorCode}.", devicePath ? "device" : "user", errorCode);
        return new PushRelayApiException(new PushRelayProblem(PushRelayErrorCodes.ServiceUnavailable, 0, Detail: errorCode));
    }

    internal static Uri ResolveBaseUri(string? relayUrl)
    {
        if (!string.IsNullOrWhiteSpace(relayUrl)
            && Uri.TryCreate(relayUrl.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback)))
        {
            var text = uri.GetLeftPart(UriPartial.Path);
            return new Uri(text.EndsWith('/') ? text : text + "/");
        }

        return new Uri(PushRelayDefaults.DefaultBaseUrl);
    }

    /// <summary>Reads the <c>wr_mbx</c> claim for display only; the relay enforces the limit itself.</summary>
    internal static int? ReadMailboxLimit(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2)
                return null;

            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
            using var document = JsonDocument.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(payload)));
            if (!document.RootElement.TryGetProperty("wr_mbx", out var claim))
                return null;

            if (claim.ValueKind == JsonValueKind.Number && claim.TryGetInt32(out var number) && number > 0)
                return number;

            return claim.ValueKind == JsonValueKind.String && int.TryParse(claim.GetString(), out var parsed) && parsed > 0 ? parsed : null;
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentException)
        {
            return null;
        }
    }
}
