using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading.Tasks;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using s00pro.Core.Domain.Exceptions;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Attachments;
using s00pro.Core.Domain.Models.CardDav;

namespace s00pro.Services;

public class s00proLogger : Is00proLogger
{
    private const string DiagnosticIdLogProperty = "DiagnosticId";
    private const int MaximumExceptionChainDepth = 16;

    private static readonly string[] ExpectedConditionTypeNames =
    [
        "Microsoft.Identity.Client.MsalServiceException",
        "Google.GoogleApiException",
        "Google.Apis.Auth.OAuth2.Responses.TokenResponseException",
        "Microsoft.Kiota.Abstractions.ApiException"
    ];

    private readonly LoggingLevelSwitch _levelSwitch = new LoggingLevelSwitch();
    private readonly IPreferencesService _preferencesService;

    public s00proLogger(IPreferencesService preferencesService)
    {
        _preferencesService = preferencesService;
        RefreshLoggingLevel();
    }

    public void RefreshLoggingLevel()
    {
#if DEBUG
        _levelSwitch.MinimumLevel = Serilog.Events.LogEventLevel.Debug;
#else
        _levelSwitch.MinimumLevel = _preferencesService.IsLoggingEnabled ? Serilog.Events.LogEventLevel.Information : Serilog.Events.LogEventLevel.Fatal;
#endif
    }

    public void SetupLogger(string fullLogFilePath)
    {
        Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.ControlledBy(_levelSwitch)
                    .WriteTo.File(fullLogFilePath, retainedFileCountLimit: 3, rollOnFileSizeLimit: true, rollingInterval: RollingInterval.Day)
                    .WriteTo.Debug()
                    .Enrich.FromLogContext()
                    .Enrich.With(new DiagnosticIdEnricher(_preferencesService))
                    .CreateLogger();
    }

    public void LogDraftUpdateFailure(Guid accountId, Guid messageId)
        => Log.Warning("Draft update failed for account {AccountId}, message {MessageId}.", accountId, messageId);

    public void TrackEvent(string eventName, Dictionary<string, string> properties = null)
    {
        Log.Information("{EventName} {@Properties}", eventName, properties);
    }

    public void CaptureException(Exception exception, string operationName = null, Dictionary<string, string> properties = null)
    {
        if (exception == null) return;
        Log.Error(exception, "{OperationName} {@Properties}", operationName ?? string.Empty, properties);
    }

    public Task UploadDiagnosticLogsAsync(string logArchivePath, string diagnosticId)
    {
        if (string.IsNullOrWhiteSpace(logArchivePath)) return Task.CompletedTask;
        Log.Information("Diagnostic logs uploaded: {DiagnosticId}", diagnosticId);
        return Task.CompletedTask;
    }

    private static bool IsExpectedCondition(Exception exception)
    {
        if (exception is HttpRequestException
            or SocketException
            or WebException
            or TimeoutException
            or OperationCanceledException
            or System.Security.Authentication.AuthenticationException
            or SynchronizerException
            or ImapValidationException
            or ImapClientPoolException
            or DavRequestException
            or GoogleAuthenticationException)
        {
            return true;
        }

        if (exception is IOException and not (FileNotFoundException or DirectoryNotFoundException or PathTooLongException or DriveNotFoundException))
        {
            return true;
        }

        for (var type = exception.GetType(); type != null; type = type.BaseType)
        {
            var typeName = type.FullName ?? string.Empty;
            if (typeName.StartsWith("MailKit.", StringComparison.Ordinal) ||
                typeName.StartsWith("Microsoft.Graph.", StringComparison.Ordinal) ||
                ExpectedConditionTypeNames.Contains(typeName))
            {
                return true;
            }
        }

        return false;
    }

    private static bool AnyInChain(Exception? exception, Func<Exception, bool> predicate, int depth = 0)
    {
        if (exception == null || depth > MaximumExceptionChainDepth)
            return false;

        if (predicate(exception))
            return true;

        if (exception is AggregateException aggregateException)
        {
            foreach (var innerException in aggregateException.InnerExceptions)
            {
                if (AnyInChain(innerException, predicate, depth + 1))
                    return true;
            }
            return false;
        }

        return AnyInChain(exception.InnerException, predicate, depth + 1);
    }

    private sealed class DiagnosticIdEnricher(IPreferencesService preferencesService) : ILogEventEnricher
    {
        public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
        {
            var diagnosticId = preferencesService.DiagnosticId;
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(DiagnosticIdLogProperty, diagnosticId));
        }
    }
}
