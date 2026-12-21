#nullable enable
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Core.Domain.Models.Settings;

/// <summary>
/// Which settings pages are listed and reachable on the current platform. The S/MIME page needs certificate
/// support from the platform. The s00pro Intelligence page is always listed because it also explains the
/// subscription to signed-out users; only its sub-pages are gated on the entitlement.
/// </summary>
public static class SettingsPageAvailability
{
    public static bool IsAvailable(s00proPage page, bool isSmimeSupported) => page switch
    {
        s00proPage.SignatureAndEncryptionPage => isSmimeSupported,
        _ => true
    };

    /// <summary>
    /// The full platform rule: besides S/MIME, the Companion page needs a tray
    /// or menu bar companion, Widgets / Live Tiles needs Windows widgets and tiles, Keyboard shortcuts needs hardware keyboard shortcut handling, and Backup and restore needs
    /// backup files the platform can save and open by path.
    /// </summary>
    public static bool IsAvailable(s00proPage page, IPlatformCapabilities capabilities) => page switch
    {
        s00proPage.CompanionSettingsPage => capabilities.Tray,
        s00proPage.WidgetsLiveTilesSettingsPage => capabilities.WidgetsAndLiveTiles,
        s00proPage.VoiceControlSettingsPage => capabilities.VoiceControl,
        s00proPage.VoiceBrainPage => capabilities.VoiceControl,
        s00proPage.KeyboardShortcutsPage => capabilities.KeyboardShortcuts,
        s00proPage.BackupRestorePage => capabilities.FileBackup,
        _ => IsAvailable(page, capabilities.Smime)
    };
}
