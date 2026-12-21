#nullable enable
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Core.Domain.Models.Settings;
using s00pro.Core.Domain.Models.Voice;
using s00pro.Messaging.Client.Navigation;
using s00pro.Messaging.Client.Shell;
using s00pro.Messaging.UI;

namespace s00pro.Core.ViewModels;

/// <summary>Voice control access level.</summary>
public enum VoiceControlAccess
{
    Basic
}

/// <summary>A microphone choice. An empty <see cref="Id"/> follows the system default.</summary>
public sealed record MicrophoneOption(string Id, string DisplayName);

/// <summary>
/// Settings › Voice Control. Without s00pro Intelligence it only introduces the feature; with it, it chooses the
/// microphone, the bubble position and whether voice control is on. The global shortcut stays in the Windows
/// page because it registers a system hotkey there.
/// </summary>
public partial class VoiceControlSettingsPageViewModel : CoreBaseViewModel,
    IRecipient<PreferenceChangedMessage>
{
    private readonly IMicrophoneService _microphoneService;
    private readonly IMailDialogService _dialogService;
    private readonly SemaphoreSlim _monitorGate = new(1, 1);
    private IDisposable? _levelMonitor;
    private CancellationTokenSource? _monitorCancellation;
    private bool _isActive;
    private bool _isWatchingMicrophones;
    private bool _isLoadingMicrophones;

    public VoiceControlSettingsPageViewModel(
        IPreferencesService preferencesService,
        IMicrophoneService microphoneService,
        IMailDialogService dialogService)
    {
        PreferencesService = preferencesService;
        _dialogService = dialogService;
        _microphoneService = microphoneService;
        Access = VoiceControlAccess.Basic;
    }

    [RelayCommand]
    private void OpenVoiceBrain() => Navigate(s00proPage.VoiceBrainPage);

    public IPreferencesService PreferencesService { get; }

    public ObservableCollection<MicrophoneOption> Microphones { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsAvailable))]
    public partial VoiceControlAccess Access { get; set; }

    public bool IsAvailable => Access == VoiceControlAccess.Basic;

    [ObservableProperty]
    public partial MicrophoneOption? SelectedMicrophone { get; set; }

    /// <summary>The selected microphone's input level, 0 to 1, while <see cref="IsTestingMicrophone"/>.</summary>
    [ObservableProperty]
    public partial double MicrophoneLevel { get; set; }

    /// <summary>
    /// The microphone is opened only while the user tests it, so visiting the page never asks for microphone access
    /// or turns on the Windows microphone indicator.
    /// </summary>
    [ObservableProperty]
    public partial bool IsTestingMicrophone { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasMicrophoneProblem), nameof(MicrophoneProblemMessage), nameof(IsMicrophoneAccessDenied))]
    public partial MicrophoneAccess MicrophoneAccess { get; set; } = MicrophoneAccess.Allowed;

    public bool HasMicrophoneProblem => IsAvailable && IsVoiceControlEnabled && MicrophoneAccess != MicrophoneAccess.Allowed;

    public bool IsMicrophoneAccessDenied => MicrophoneAccess == MicrophoneAccess.Denied;

    public string MicrophoneProblemMessage => MicrophoneAccess switch
    {
        MicrophoneAccess.Denied => Translator.VoiceControlSettings_Microphone_AccessDenied,
        MicrophoneAccess.NoDevice => Translator.VoiceControlSettings_Microphone_NoDevice,
        MicrophoneAccess.Unavailable => Translator.VoiceControlSettings_Microphone_Unavailable,
        _ => string.Empty
    };

    public bool IsVoiceControlEnabled
    {
        get => PreferencesService.IsVoiceControlEnabled;
        set
        {
            if (PreferencesService.IsVoiceControlEnabled == value) return;
            PreferencesService.IsVoiceControlEnabled = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasMicrophoneProblem));
            if (!value)
                IsTestingMicrophone = false;
        }
    }

    /// <summary>
    /// Runs voice plans without Yes. Turning it on asks first; risky steps keep their second confirmation either way.
    /// </summary>
    public bool IsAutoConfirmEnabled
    {
        get => PreferencesService.IsVoiceAutoConfirmEnabled;
        set
        {
            if (PreferencesService.IsVoiceAutoConfirmEnabled == value) return;

            if (!value)
            {
                PreferencesService.IsVoiceAutoConfirmEnabled = false;
                OnPropertyChanged();
                return;
            }

            _ = ConfirmAutoConfirmAsync();
        }
    }

    private async Task ConfirmAutoConfirmAsync()
    {
        var accepted = false;
        try
        {
            accepted = await _dialogService.ShowConfirmationDialogAsync(
                Translator.VoiceControlSettings_AutoConfirm_DialogMessage,
                Translator.VoiceControlSettings_AutoConfirm_DialogTitle,
                Translator.VoiceControlSettings_AutoConfirm_DialogConfirm);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Could not ask to turn on voice auto-confirm.");
        }

        // The switch already shows "on"; raising the change puts it back when the user declined.
        await ExecuteUIThread(() =>
        {
            if (accepted)
                PreferencesService.IsVoiceAutoConfirmEnabled = true;
            OnPropertyChanged(nameof(IsAutoConfirmEnabled));
        });
    }
    public VoiceBubblePosition SelectedPosition
    {
        get => PreferencesService.VoiceBubblePosition;
        set
        {
            if (PreferencesService.VoiceBubblePosition == value) return;
            PreferencesService.VoiceBubblePosition = value;
            OnPropertyChanged();
        }
    }

    public override void OnNavigatedTo(NavigationMode mode, object? parameters)
    {
        base.OnNavigatedTo(mode, parameters);

        _isActive = true;
        ApplyAccess(Access);
        _ = RefreshAccessAsync();
    }

    public override void OnNavigatedFrom(NavigationMode mode, object? parameters)
    {
        base.OnNavigatedFrom(mode, parameters);

        _isActive = false;
        WatchMicrophones(false);
        IsTestingMicrophone = false;
        _ = StopLevelMonitorAsync();
    }

    protected override void RegisterRecipients()
    {
        base.RegisterRecipients();

        Messenger.Register<PreferenceChangedMessage>(this);
    }

    protected override void UnregisterRecipients()
    {
        base.UnregisterRecipients();

        Messenger.Unregister<PreferenceChangedMessage>(this);
    }

    public void Receive(PreferenceChangedMessage message)
    {
        switch (message.PropertyName)
        {
            case nameof(IPreferencesService.IsVoiceControlEnabled):
                _ = ExecuteUIThread(() =>
                {
                    OnPropertyChanged(nameof(IsVoiceControlEnabled));
                    OnPropertyChanged(nameof(HasMicrophoneProblem));
                });
                break;
            case nameof(IPreferencesService.VoiceBubblePosition):
                _ = ExecuteUIThread(() => OnPropertyChanged(nameof(SelectedPosition)));
                break;
        }
    }

    partial void OnSelectedMicrophoneChanged(MicrophoneOption? value)
    {
        if (_isLoadingMicrophones || value is null)
            return;

        if (!string.Equals(PreferencesService.VoiceMicrophoneDeviceId, value.Id, StringComparison.Ordinal))
            PreferencesService.VoiceMicrophoneDeviceId = value.Id;

        if (IsTestingMicrophone)
            _ = RestartLevelMonitorAsync();
    }

    partial void OnIsTestingMicrophoneChanged(bool value)
    {
        if (value)
            _ = RestartLevelMonitorAsync();
        else
            _ = StopLevelMonitorAsync();
    }

    private void Navigate(s00proPage page)
        => Messenger.Send(new BreadcrumbNavigationRequested(SettingsCatalog.Title(page), page));

    private async Task RefreshAccessAsync()
    {
        await ExecuteUIThread(() => ApplyAccess(VoiceControlAccess.Basic));
    }

    // Microphones and the voice mode are always enabled.
    private void ApplyAccess(VoiceControlAccess access)
    {
        Access = access;
        OnPropertyChanged(nameof(HasMicrophoneProblem));

        var isUsable = _isActive;
        WatchMicrophones(isUsable);
        if (isUsable)
        {
            _ = LoadMicrophonesAsync();
        }
        else
        {
            IsTestingMicrophone = false;
        }
    }

    private void WatchMicrophones(bool watch)
    {
        if (watch == _isWatchingMicrophones)
            return;

        _isWatchingMicrophones = watch;
        if (watch)
            _microphoneService.DevicesChanged += MicrophoneDevicesChanged;
        else
            _microphoneService.DevicesChanged -= MicrophoneDevicesChanged;
    }

    private static VoiceControlAccess ToAccess()
        => VoiceControlAccess.Basic;

    private void MicrophoneDevicesChanged(object? sender, EventArgs e)
    {
        if (_isActive)
            _ = ExecuteUIThread(() => _ = LoadMicrophonesAsync());
    }

    private async Task LoadMicrophonesAsync()
    {
        var devices = await _microphoneService.GetDevicesAsync().ConfigureAwait(false);

        await ExecuteUIThread(() =>
        {
            if (!_isActive)
                return;

            var defaultDevice = devices.FirstOrDefault(device => device.IsDefault);
            var defaultName = defaultDevice is null
                ? Translator.VoiceControlSettings_Microphone_SystemDefault
                : string.Format(Translator.VoiceControlSettings_Microphone_SystemDefaultNamed, defaultDevice.Name);

            _isLoadingMicrophones = true;
            try
            {
                Microphones.Clear();
                Microphones.Add(new MicrophoneOption(string.Empty, defaultName));
                foreach (var device in devices)
                    Microphones.Add(new MicrophoneOption(device.Id, device.Name));

                // A saved microphone that is unplugged stays saved, so it is used again when it returns.
                var savedId = PreferencesService.VoiceMicrophoneDeviceId;
                SelectedMicrophone = Microphones.FirstOrDefault(option => string.Equals(option.Id, savedId, StringComparison.OrdinalIgnoreCase))
                    ?? Microphones[0];
            }
            finally
            {
                _isLoadingMicrophones = false;
            }

            MicrophoneAccess = devices.Count == 0 ? MicrophoneAccess.NoDevice : _microphoneService.GetAccessStatus();
            if (MicrophoneAccess != MicrophoneAccess.Allowed)
                IsTestingMicrophone = false;
        });

        if (IsTestingMicrophone)
            await RestartLevelMonitorAsync().ConfigureAwait(false);
    }

    private async Task RestartLevelMonitorAsync()
    {
        await _monitorGate.WaitAsync().ConfigureAwait(false);
        try
        {
            StopLevelMonitorCore();

            if (!_isActive || !IsAvailable || !IsVoiceControlEnabled || !IsTestingMicrophone)
            {
                await ExecuteUIThread(() => MicrophoneLevel = 0);
                return;
            }

            var cancellation = new CancellationTokenSource();
            _monitorCancellation = cancellation;

            var result = await _microphoneService
                .StartLevelMonitorAsync(PreferencesService.VoiceMicrophoneDeviceId, OnLevelChanged, cancellation.Token)
                .ConfigureAwait(false);

            if (cancellation.IsCancellationRequested || !_isActive || !IsTestingMicrophone)
            {
                result.Session?.Dispose();
                return;
            }

            _levelMonitor = result.Session;
            await ExecuteUIThread(() =>
            {
                MicrophoneAccess = result.Access;
                if (result.Access != MicrophoneAccess.Allowed)
                {
                    MicrophoneLevel = 0;
                    IsTestingMicrophone = false;
                }
            });
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Could not start the microphone level for voice control settings.");
            await ExecuteUIThread(() => MicrophoneAccess = MicrophoneAccess.Unavailable);
        }
        finally
        {
            _monitorGate.Release();
        }
    }

    private async Task StopLevelMonitorAsync()
    {
        _monitorCancellation?.Cancel();
        await _monitorGate.WaitAsync().ConfigureAwait(false);
        try
        {
            StopLevelMonitorCore();
        }
        finally
        {
            _monitorGate.Release();
        }

        await ExecuteUIThread(() => MicrophoneLevel = 0);
    }

    private void StopLevelMonitorCore()
    {
        _monitorCancellation?.Cancel();
        _monitorCancellation?.Dispose();
        _monitorCancellation = null;

        var monitor = _levelMonitor;
        _levelMonitor = null;

        try
        {
            monitor?.Dispose();
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "Could not stop the microphone level monitor.");
        }
    }

    private void OnLevelChanged(double level)
    {
        if (_isActive && IsTestingMicrophone)
            _ = ExecuteUIThread(() => MicrophoneLevel = level);
    }
}
