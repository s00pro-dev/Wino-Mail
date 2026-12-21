#nullable enable
using System.Threading.Tasks;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.ViewModels.Activation;

/// <summary>
/// What the shared activation and notification routing needs from a head's window and shell host.
/// Each head implements it over its navigation service (AppKit, UIKit, WinUI).
/// </summary>
public interface IApplicationShellHost
{
    /// <summary>The shell exists, finished activating and shows <paramref name="mode"/>.</summary>
    bool IsShellActive(s00proApplicationMode mode);

    /// <summary>
    /// Shows the shell in <paramref name="mode"/> (creating it when needed) and brings the window forward.
    /// False when the shell cannot be shown, for example while account setup owns the window.
    /// </summary>
    Task<bool> EnsureShellAsync(s00proApplicationMode mode, object? parameter = null);

    /// <summary>Shows Settings on <paramref name="page"/>.</summary>
    Task ShowSettingsAsync(s00proPage page, object? parameter);

    /// <summary>Presents an opened message file read-only. False when it could not be shown.</summary>
    Task<bool> OpenMailFileAsync(string path, byte[] content);
}
