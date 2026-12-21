using System.IO;
using s00pro.Core.Domain.Extensions;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Services;

public class ApplicationConfiguration : IApplicationConfiguration
{
    public const string SharedFolderName = "s00proShared";
    public const string OfflineDemoMarkerFileName = "s00pro-offline-demo";

    private string _applicationDataFolderPath;
    private string _mimeStorageFolderPath;
    private string _calendarAttachmentsFolderPath;

    public string ApplicationDataFolderPath
    {
        get => _applicationDataFolderPath;
        set
        {
            _applicationDataFolderPath = value;
            _mimeStorageFolderPath = null;
            _calendarAttachmentsFolderPath = null;
            MailAccountReauthenticationExtensions.IsOfflineDemoMode =
                !string.IsNullOrEmpty(value) && File.Exists(Path.Combine(value, OfflineDemoMarkerFileName));
        }
    }

    public string MimeStorageFolderPath => _mimeStorageFolderPath ??= EnsureSubfolder("Mime");

    public string CalendarAttachmentsFolderPath => _calendarAttachmentsFolderPath ??= EnsureSubfolder("CalendarAttachments");
    public bool AllowLegacyDataMigration { get; set; }
    public string ApplicationDisplayName { get; set; } = "s00pro Mail";
    public string PublisherSharedFolderPath { get; set; }
    public string ApplicationTempFolderPath { get; set; }

    public string SentryDNS => "https://81365d32d74c6f223a0674a2fb7bade5@o4509722249134080.ingest.de.sentry.io/4509722259095632";

    private string EnsureSubfolder(string name)
    {
        var path = Path.Combine(ApplicationDataFolderPath, name);
        Directory.CreateDirectory(path);
        return path;
    }
}
