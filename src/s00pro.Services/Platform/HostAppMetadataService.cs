#nullable enable
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Services.Platform;

/// <summary>Metadata supplied by the application head, without assuming an MSIX identity (macOS, iOS, Android).</summary>
/// <remarks>
/// <paramref name="buildNumber"/> (CFBundleVersion on Apple, the version code on Android) becomes the build
/// string when present. <paramref name="platformDisplayName"/> is the head's platform name ("Mac", "iPhone", "Android").
/// </remarks>
#pragma warning disable CS9113
public sealed class HostAppMetadataService(string appVersion, string packageName, bool isDebug, string? buildNumber, string platformDisplayName) : IAppMetadataService
{
    public string AppVersion => appVersion;
    public string PackageName => packageName;
    public string BuildConfiguration => isDebug ? "Debug" : "Release";
    public string PlatformDisplayName => platformDisplayName;
}
#pragma warning restore CS9113
