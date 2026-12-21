using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace s00pro.Core.Domain.Interfaces;

public interface Is00proLogger
{
    void LogDraftUpdateFailure(Guid accountId, Guid messageId);
    void SetupLogger(string fullLogFilePath);
    void RefreshLoggingLevel();
    void TrackEvent(string eventName, Dictionary<string, string> properties = null);
    void CaptureException(Exception exception, string operationName = null, Dictionary<string, string> properties = null);
    Task UploadDiagnosticLogsAsync(string logArchivePath, string diagnosticId);
}
