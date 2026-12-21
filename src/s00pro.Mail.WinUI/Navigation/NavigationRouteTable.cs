#nullable enable

using System;
using System.Collections.Generic;
using s00pro.Calendar.Views;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.WinUI.Views;
using s00pro.Mail.WinUI.Views.Calendar;
using s00pro.Views;
using s00pro.Views.Account;
using s00pro.Views.Mail;
using s00pro.Views.Settings;
using s00pro.Views.ToDo;

namespace s00pro.Mail.WinUI.Navigation;

/// <summary>
/// Single source of truth for every navigable page: its view type, owning mode, default
/// frame and navigation role.
/// </summary>
public static class NavigationRouteTable
{
    private static readonly NavigationRoute[] Routes =
    [
        // ---- Mail ----------------------------------------------------------------
        Root(s00proPage.MailListPage, typeof(MailListPage), s00proApplicationMode.Mail),
        Rendering(s00proPage.MailRenderingPage, typeof(MailRenderingPage), s00proApplicationMode.Mail),
        Rendering(s00proPage.ComposePage, typeof(ComposePage), s00proApplicationMode.Mail),
        Rendering(s00proPage.TestPage, typeof(TestPage), s00proApplicationMode.Mail),
        Rendering(s00proPage.IdlePage, typeof(IdlePage), mode: null),

        // ---- Calendar ------------------------------------------------------------
        Root(s00proPage.CalendarPage, typeof(CalendarPage), s00proApplicationMode.Calendar),
        Detail(s00proPage.EventDetailsPage, typeof(EventDetailsPage), s00proApplicationMode.Calendar),
        Detail(s00proPage.CalendarEventComposePage, typeof(CalendarEventComposePage), s00proApplicationMode.Calendar),

        // ---- Contacts ------------------------------------------------------------
        Root(s00proPage.ContactsPage, typeof(ContactsPage), s00proApplicationMode.Contacts),
        Detail(s00proPage.ContactEditPage, typeof(ContactEditPage), s00proApplicationMode.Contacts),

        // ---- To Do --------------------------------------------------------------
        Root(s00proPage.ToDoPage, typeof(ToDoPage), s00proApplicationMode.Tasks),

        // ---- Settings ------------------------------------------------------------
        Root(s00proPage.SettingsPage, typeof(SettingsPage), s00proApplicationMode.Settings),
        Settings(s00proPage.SettingOptionsPage, typeof(SettingOptionsPage)),
        Settings(s00proPage.ManageAccountsPage, typeof(AccountManagementPage)),
        Settings(s00proPage.AccountManagementPage, typeof(AccountManagementPage)),
        Settings(s00proPage.AccountDetailsPage, typeof(AccountDetailsPage)),
        Settings(s00proPage.MergedAccountDetailsPage, typeof(AccountGroupDetailsPage)),
        Settings(s00proPage.FolderCustomizationPage, typeof(FolderCustomizationPage)),
        Settings(s00proPage.SignatureManagementPage, typeof(SignatureManagementPage)),
        Settings(s00proPage.SignatureAndEncryptionPage, typeof(SignatureAndEncryptionPage)),
        Settings(s00proPage.AboutPage, typeof(AboutPage)),
        Settings(s00proPage.PersonalizationPage, typeof(PersonalizationPage)),
        Settings(s00proPage.ApplicationThemeGalleryPage, typeof(ApplicationThemeGalleryPage)),
        Settings(s00proPage.ApplicationThemeEditorPage, typeof(ApplicationThemeEditorPage)),
        Settings(s00proPage.PrivacySecurityPage, typeof(PrivacySecurityPage)),
        Settings(s00proPage.RemoteContentRulesPage, typeof(RemoteContentRulesPage)),
        Settings(s00proPage.MessageListPage, typeof(MessageListPage)),
        Settings(s00proPage.NotificationSettingsPage, typeof(NotificationSettingsPage)),
        Settings(s00proPage.UnreadBadgeSettingsPage, typeof(UnreadBadgeSettingsPage)),
        Settings(s00proPage.AccountUnreadBadgePage, typeof(AccountUnreadBadgePage)),
        Settings(s00proPage.ReadComposePanePage, typeof(ReadComposePanePage)),
        Settings(s00proPage.ReaderActionsPage, typeof(ReaderActionsPage)),
        Settings(s00proPage.AppPreferencesPage, typeof(AppPreferencesPage)),
        Settings(s00proPage.CompanionSettingsPage, typeof(CompanionSettingsPage)),
        Settings(s00proPage.VoiceControlSettingsPage, typeof(VoiceControlSettingsPage)),
        Settings(s00proPage.WidgetsLiveTilesSettingsPage, typeof(WidgetsLiveTilesSettingsPage)),
        Settings(s00proPage.MailPreferencesPage, typeof(MailPreferencesPage)),
        Settings(s00proPage.BackupRestorePage, typeof(BackupRestorePage)),
        Settings(s00proPage.AliasManagementPage, typeof(AliasManagementPage)),
        Settings(s00proPage.MailCategoryManagementPage, typeof(MailCategoryManagementPage)),
        Settings(s00proPage.MailFiltersPage, typeof(MailFiltersPage)),
        Settings(s00proPage.MailFilterEditorPage, typeof(MailFilterEditorPage)),
        Settings(s00proPage.ImapCalDavSettingsPage, typeof(ImapCalDavSettingsPage)),
        Settings(s00proPage.KeyboardShortcutsPage, typeof(KeyboardShortcutsPage)),
        Settings(s00proPage.EmailTemplatesPage, typeof(EmailTemplatesPage)),
        Settings(s00proPage.CreateEmailTemplatePage, typeof(CreateEmailTemplatePage)),
        Settings(s00proPage.StoragePage, typeof(StoragePage)),
        Settings(s00proPage.CalendarSettingsPage, typeof(CalendarPreferenceSettingsPage)),
        Settings(s00proPage.CalendarPreferenceSettingsPage, typeof(CalendarPreferenceSettingsPage)),
        Settings(s00proPage.CalendarRenderingSettingsPage, typeof(CalendarRenderingSettingsPage)),
        Settings(s00proPage.CalendarAccountSettingsPage, typeof(CalendarAccountSettingsPage)),
        Settings(s00proPage.ContactsPreferenceSettingsPage, typeof(ContactsPreferenceSettingsPage)),
        Settings(s00proPage.ToDoPreferenceSettingsPage, typeof(ToDoPreferenceSettingsPage)),

        // ---- Account setup wizard ------------------------------------------------
        new(s00proPage.WelcomeHostPage, typeof(WelcomeHostPage), null, NavigationReferenceFrame.ShellFrame, RouteKind.Standalone),
        Wizard(s00proPage.WelcomePageV2, typeof(WelcomePageV2)),
        Wizard(s00proPage.ProviderSelectionPage, typeof(ProviderSelectionPage)),
        Wizard(s00proPage.AccountSetupProgressPage, typeof(AccountSetupProgressPage)),
        Wizard(s00proPage.SpecialImapCredentialsPage, typeof(SpecialImapCredentialsPage))
    ];

    private static readonly Dictionary<s00proPage, NavigationRoute> RoutesByPage = BuildPageIndex();
    private static readonly Dictionary<Type, NavigationRoute> RoutesByType = BuildTypeIndex();

    public static IReadOnlyList<NavigationRoute> All => Routes;

    public static NavigationRoute? Find(s00proPage page)
        => RoutesByPage.TryGetValue(page, out var route) ? route : null;

    /// <summary>
    /// Reverse lookup for back stack entries, which only carry the view type.
    /// Pages sharing a view type resolve to the first declared route.
    /// </summary>
    public static NavigationRoute? Find(Type? pageType)
        => pageType != null && RoutesByType.TryGetValue(pageType, out var route) ? route : null;

    public static Type? GetPageType(s00proPage page) => Find(page)?.PageType;

    public static bool IsAllowedIn(s00proApplicationMode mode, Type? pageType)
        => Find(pageType)?.IsAllowedIn(mode) == true;

    private static NavigationRoute Root(s00proPage page, Type pageType, s00proApplicationMode mode)
        => new(page, pageType, mode, NavigationReferenceFrame.InnerShellFrame, RouteKind.ModeRoot);

    private static NavigationRoute Detail(s00proPage page, Type pageType, s00proApplicationMode mode)
        => new(page, pageType, mode, NavigationReferenceFrame.InnerShellFrame, RouteKind.Detail);

    private static NavigationRoute Rendering(s00proPage page, Type pageType, s00proApplicationMode? mode)
        => new(page, pageType, mode, NavigationReferenceFrame.RenderingFrame, RouteKind.Rendering);

    private static NavigationRoute Settings(s00proPage page, Type pageType)
        => new(page, pageType, s00proApplicationMode.Settings, NavigationReferenceFrame.InnerShellFrame, RouteKind.Hosted);

    private static NavigationRoute Wizard(s00proPage page, Type pageType)
        => new(page, pageType, null, NavigationReferenceFrame.ShellFrame, RouteKind.Hosted);

    private static Dictionary<s00proPage, NavigationRoute> BuildPageIndex()
    {
        var index = new Dictionary<s00proPage, NavigationRoute>(Routes.Length);

        foreach (var route in Routes)
        {
            index[route.Page] = route;
        }

        return index;
    }

    private static Dictionary<Type, NavigationRoute> BuildTypeIndex()
    {
        var index = new Dictionary<Type, NavigationRoute>(Routes.Length);

        foreach (var route in Routes)
        {
            // Some logical pages share a view type (ManageAccountsPage / AccountManagementPage).
            // The first declaration wins so the reverse lookup stays deterministic.
            if (!index.ContainsKey(route.PageType))
            {
                index.Add(route.PageType, route);
            }
        }

        return index;
    }
}
