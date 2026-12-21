using s00pro.Core.Domain.Enums;
using s00pro.Core.ViewModels;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Android.Views.Settings.Pages;
using s00pro.Mail.ViewModels;

namespace s00pro.Mail.Android.Views.Settings;

/// <summary>
/// The Settings routes (iOS SettingsPageRoutes, the Mac MacPageRegistry.Settings*.cs): every Settings page is a
/// <see cref="AndroidPageHost.Settings"/> page, shown by <see cref="SettingsHostFragment"/>. Settings is never a mode:
/// the account avatar and <c>ChangeApplicationMode(Settings)</c> open the <see cref="s00proPage.SettingsPage"/> root list.
/// Pages without an Android meaning (Companion, Backup and restore, Keyboard shortcuts, S/MIME) are not routed and the
/// shared <c>SettingsCatalog</c> does not list them (IPlatformCapabilities).
/// </summary>
public static partial class SettingsPageRoutes
{
    public static AndroidPageRegistry RegisterSettingsPages(this AndroidPageRegistry registry)
    {
        const AndroidPageHost host = AndroidPageHost.Settings;
        // The Windows home grid and the Settings mode open the root list.
        registry.Register<SettingsRootFragment, SettingOptionsPageViewModel>(s00proPage.SettingsPage, host);
        registry.Register<SettingsRootFragment, SettingOptionsPageViewModel>(s00proPage.SettingOptionsPage, host);

        // Windows pane order; account sub-pages follow Manage accounts.
        registry.Register<AppPreferencesPageFragment, AppPreferencesPageViewModel>(s00proPage.AppPreferencesPage, host,
            static (vm, mode, parameter) => vm.InitializeNavigationAsync(mode, parameter));
        RegisterPersonalizationPages(registry);
        RegisterGeneralAndMailPages(registry);
        RegisterCalendarContactsToDoPages(registry);
        RegisterAccountPages(registry);
        Registers00proAccountPages(registry);
        return registry;
    }

    // Each group lives in its own file (SettingsPageRoutes.<Group>.cs) beside its pages.
    static partial void RegisterPersonalizationPages(AndroidPageRegistry registry);
    static partial void RegisterGeneralAndMailPages(AndroidPageRegistry registry);
    static partial void RegisterCalendarContactsToDoPages(AndroidPageRegistry registry);
    static partial void RegisterAccountPages(AndroidPageRegistry registry);
    static partial void Registers00proAccountPages(AndroidPageRegistry registry);
}
