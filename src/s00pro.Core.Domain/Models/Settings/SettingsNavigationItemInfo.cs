using System;
using System.Collections.Generic;
using System.Linq;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Navigation;

namespace s00pro.Core.Domain.Models.Settings;

public sealed class SettingsNavigationItemInfo(
    s00proPage? pageType,
    string title,
    string description,
    s00proIconGlyph icon = s00proIconGlyph.None,
    bool isSeparator = false,
    string searchKeywords = "",
    SettingsNavigationRoute navigationRoute = null)
{
    public s00proPage? PageType { get; } = pageType;
    public string Title { get; } = title;
    public string Description { get; } = description;
    public s00proIconGlyph Icon { get; } = icon;
    public bool IsSeparator { get; } = isSeparator;
    public string SearchKeywords { get; } = searchKeywords;
    public SettingsNavigationRoute NavigationRoute { get; } = navigationRoute;
}

/// <summary>
/// One row of the settings pane: either a page at the root, or a collapsible mode group.
/// </summary>
public sealed class SettingsNavigationPaneNode
{
    public SettingsNavigationPaneNode(SettingsNavigationItemInfo item)
    {
        Item = item;
        Title = item.Title;
        Icon = item.Icon;
    }

    public SettingsNavigationPaneNode(string title, s00proIconGlyph icon, IReadOnlyList<SettingsNavigationItemInfo> children)
    {
        Title = title;
        Icon = icon;
        Children = children;
    }

    /// <summary>The page this row navigates to. Null for a group.</summary>
    public SettingsNavigationItemInfo Item { get; }

    public string Title { get; }

    public s00proIconGlyph Icon { get; }

    /// <summary>The pages inside this group. Null for a root-level page.</summary>
    public IReadOnlyList<SettingsNavigationItemInfo> Children { get; }

    public bool IsGroup => Children is not null;
}

public static class SettingsNavigationInfoProvider
{
    public static IReadOnlyList<SettingsNavigationItemInfo> GetNavigationItems(string manageAccountsDescription = "")
    {
        return
        [
            new(s00proPage.SettingOptionsPage,
                Translator.SettingsHome_Title,
                Translator.SettingsOptions_HeroDescription,
                s00proIconGlyph.Home),
            new(s00proPage.ManageAccountsPage,
                Translator.SettingsManageAccountSettings_Title,
                manageAccountsDescription,
                s00proIconGlyph.ManageAccounts,
                searchKeywords: Translator.SettingsSearch_ManageAccounts_Keywords),
            new(null, Translator.SettingsOptions_GeneralSection, string.Empty, s00proIconGlyph.Settings, isSeparator: true),
            new(s00proPage.AppPreferencesPage,
                Translator.SettingsGeneral_Title,
                Translator.SettingsGeneral_Description,
                s00proIconGlyph.Desktop,
                searchKeywords: Translator.SettingsSearch_General_Keywords),
            new(s00proPage.NotificationSettingsPage,
                Translator.NotificationSettings_Title,
                Translator.NotificationSettings_Description,
                s00proIconGlyph.Alert,
                searchKeywords: Translator.NotificationSettings_SearchKeywords),
            new(s00proPage.CompanionSettingsPage,
                Translator.CompanionSettings_Title,
                Translator.CompanionSettings_Description,
                s00proIconGlyph.Companion,
                searchKeywords: Translator.CompanionSettings_SearchKeywords),
            new(s00proPage.WidgetsLiveTilesSettingsPage,
                Translator.WidgetsLiveTilesSettings_Title,
                Translator.WidgetsLiveTilesSettings_Description,
                s00proIconGlyph.Board,
                searchKeywords: Translator.WidgetsLiveTilesSettings_SearchKeywords),
            new(s00proPage.PersonalizationPage,
                Translator.SettingsPersonalization_Title,
                Translator.SettingsPersonalization_Description,
                s00proIconGlyph.PaintBrush,
                searchKeywords: Translator.SettingsSearch_Personalization_Keywords),
            new(s00proPage.PrivacySecurityPage,
                Translator.PrivacySecurity_Title,
                Translator.PrivacySecurity_Description,
                s00proIconGlyph.Shield,
                searchKeywords: Translator.SettingsSearch_PrivacySecurity_Keywords),
            new(s00proPage.KeyboardShortcutsPage,
                Translator.Settings_KeyboardShortcuts_Title,
                Translator.Settings_KeyboardShortcuts_Description,
                s00proIconGlyph.Keyboard,
                searchKeywords: Translator.SettingsSearch_KeyboardShortcuts_Keywords),
            new(s00proPage.BackupRestorePage,
                Translator.SettingsBackupRestore_Title,
                Translator.SettingsBackupRestore_Description_Device,
                s00proIconGlyph.ArrowSyncCircle,
                searchKeywords: Translator.SettingsSearch_BackupRestore_Keywords),
            new(s00proPage.AboutPage,
                Translator.SettingsAbout_Title,
                Translator.SettingsAbout_Description,
                s00proIconGlyph.Info,
                searchKeywords: Translator.SettingsSearch_About_Keywords),
            new(null, Translator.SettingsOptions_MailSection, string.Empty, s00proIconGlyph.Mail, isSeparator: true),
            new(s00proPage.MailPreferencesPage,
                Translator.SettingsMailPreferences_Title,
                Translator.SettingsMailPreferences_Description,
                s00proIconGlyph.Settings,
                searchKeywords: Translator.SettingsSearch_MailPreferences_Keywords),
            new(s00proPage.MessageListPage,
                Translator.SettingsMessageList_Title,
                Translator.SettingsMessageList_Description,
                s00proIconGlyph.List,
                searchKeywords: Translator.SettingsSearch_MessageList_Keywords),
            new(s00proPage.UnreadBadgeSettingsPage,
                Translator.UnreadBadges_Title,
                Translator.UnreadBadges_Description,
                s00proIconGlyph.AlertBadge,
                searchKeywords: Translator.SettingsSearch_UnreadBadges_Keywords),
            new(s00proPage.ReadComposePanePage,
                Translator.SettingsReadComposePane_Title,
                Translator.SettingsReadComposePane_Description,
                s00proIconGlyph.Message,
                searchKeywords: Translator.SettingsSearch_ReadComposePane_Keywords),
            new(s00proPage.SignatureAndEncryptionPage,
                Translator.SettingsSignatureAndEncryption_Title,
                Translator.SettingsSignatureAndEncryption_Description,
                s00proIconGlyph.Signature,
                searchKeywords: Translator.SettingsSearch_SignatureAndEncryption_Keywords),
            new(s00proPage.EmailTemplatesPage,
                Translator.SettingsEmailTemplates_Title,
                Translator.SettingsEmailTemplates_Description,
                s00proIconGlyph.Edit),
            new(s00proPage.StoragePage,
                Translator.SettingsStorage_Title,
                Translator.SettingsStorage_Description,
                s00proIconGlyph.Storage,
                searchKeywords: Translator.SettingsSearch_Storage_Keywords),
            new(null, Translator.SettingsOptions_CalendarSection, string.Empty, s00proIconGlyph.Calendar, isSeparator: true),
            new(s00proPage.CalendarPreferenceSettingsPage,
                Translator.CalendarSettings_Preferences_Title,
                Translator.CalendarSettings_Preferences_Description,
                s00proIconGlyph.Settings,
                searchKeywords: Translator.SettingsSearch_CalendarSettings_Keywords),
            new(s00proPage.CalendarRenderingSettingsPage,
                Translator.CalendarSettings_Rendering_Title,
                Translator.CalendarSettings_Rendering_Description,
                s00proIconGlyph.CalendarMonth,
                searchKeywords: Translator.SettingsSearch_CalendarSettings_Keywords),
            new(null, Translator.SettingsOptions_PeopleSection, string.Empty, s00proIconGlyph.People, isSeparator: true),
            new(s00proPage.ContactsPreferenceSettingsPage,
                Translator.PeopleSettings_Title,
                Translator.PeopleSettings_Description,
                s00proIconGlyph.Settings,
                searchKeywords: Translator.PeopleSettings_SearchKeywords),
            new(null, Translator.SettingsOptions_ToDoSection, string.Empty, s00proIconGlyph.CheckmarkCircle, isSeparator: true),
            new(s00proPage.ToDoPreferenceSettingsPage,
                Translator.ToDoSettings_Title,
                Translator.ToDoSettings_Description,
                s00proIconGlyph.Settings,
                searchKeywords: Translator.ToDoSettings_SearchKeywords)
        ];
    }

    /// <summary>
    /// The pane projection of <see cref="GetNavigationItems"/>. Entries before the first separator
    /// stay flat at the root; every separator afterwards becomes a collapsible group holding the
    /// entries that follow it.
    /// <para>
    /// This is a presentation shape only. Groups are never navigation targets, so
    /// <see cref="GetRootPage"/>, <see cref="GetPageTitle"/> and settings search continue to work
    /// against the flat list.
    /// </para>
    /// </summary>
    public static IReadOnlyList<SettingsNavigationPaneNode> GetPaneNodes(string manageAccountsDescription = "")
    {
        var nodes = new List<SettingsNavigationPaneNode>();
        List<SettingsNavigationItemInfo> currentGroupItems = null;

        foreach (var item in GetNavigationItems(manageAccountsDescription))
        {
            if (item.IsSeparator)
            {
                currentGroupItems = [];
                nodes.Add(new SettingsNavigationPaneNode(item.Title, item.Icon, currentGroupItems));
                continue;
            }

            if (!item.PageType.HasValue)
                continue;

            if (currentGroupItems is null)
            {
                nodes.Add(new SettingsNavigationPaneNode(item));
                continue;
            }

            currentGroupItems.Add(item);
        }

        // A separator with nothing under it would render as an empty, unopenable group.
        return [.. nodes.Where(node => !node.IsGroup || node.Children.Count > 0)];
    }

    /// <summary>
    /// Finds the group that owns a page, so the pane can expand it when navigation or settings
    /// search lands inside a collapsed group. Returns null for a root-level page.
    /// </summary>
    public static string GetOwningGroupTitle(s00proPage pageType, string manageAccountsDescription = "")
    {
        var rootPage = GetRootPage(pageType);

        foreach (var node in GetPaneNodes(manageAccountsDescription))
        {
            if (node.IsGroup && node.Children.Any(child => child.PageType == rootPage))
                return node.Title;
        }

        return null;
    }

    public static IReadOnlyList<SettingsNavigationItemInfo> Search(string query, string manageAccountsDescription = "")
        => Search(query, manageAccountsDescription, []);

    public static IReadOnlyList<SettingsNavigationItemInfo> Search(
        string query,
        string manageAccountsDescription,
        IEnumerable<SettingsNavigationItemInfo> additionalItems)
    {
        if (string.IsNullOrWhiteSpace(query))
            return [];

        var normalizedQuery = NormalizeSearchText(query);

        if (string.IsNullOrWhiteSpace(normalizedQuery))
            return [];

        var queryTerms = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return GetNavigationItems(manageAccountsDescription)
            .Concat(additionalItems ?? [])
            .Where(item => item.PageType.HasValue && !item.IsSeparator && item.PageType.Value != s00proPage.SettingOptionsPage)
            .Select(item => new
            {
                Item = item,
                Score = CalculateSearchScore(item, normalizedQuery, queryTerms)
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.Item.Title)
            .Select(x => x.Item)
            .ToList();
    }

    public static SettingsNavigationItemInfo GetInfo(s00proPage pageType, string manageAccountsDescription = "")
    {
        var rootPage = GetRootPage(pageType);
        return GetNavigationItems(manageAccountsDescription)
            .FirstOrDefault(item => item.PageType == rootPage)
            ?? GetNavigationItems(manageAccountsDescription).First(item => item.PageType == s00proPage.SettingOptionsPage);
    }

    public static string GetPageTitle(s00proPage pageType)
        => pageType switch
        {
            s00proPage.SettingOptionsPage => Translator.MenuSettings,
            s00proPage.ManageAccountsPage => Translator.SettingsManageAccountSettings_Title,
            s00proPage.AccountManagementPage => Translator.SettingsManageAccountSettings_Title,
            s00proPage.PersonalizationPage => Translator.SettingsPersonalization_Title,
            s00proPage.ApplicationThemeGalleryPage => Translator.ApplicationThemeGallery_Title,
            s00proPage.ApplicationThemeEditorPage => Translator.ApplicationThemeEditor_CreateTitle,
            s00proPage.PrivacySecurityPage => Translator.PrivacySecurity_Title,
            s00proPage.RemoteContentRulesPage => Translator.RemoteContentRules_Title,
            s00proPage.AboutPage => Translator.SettingsAbout_Title,
            s00proPage.MessageListPage => Translator.SettingsMessageList_Title,
            s00proPage.NotificationSettingsPage => Translator.NotificationSettings_Title,
            s00proPage.UnreadBadgeSettingsPage => Translator.UnreadBadges_Title,
            s00proPage.AccountUnreadBadgePage => Translator.UnreadBadges_Title,
            s00proPage.ReadComposePanePage => Translator.SettingsReadComposePane_Title,
            s00proPage.ReaderActionsPage => Translator.ReaderActions_Title,
            s00proPage.AppPreferencesPage => Translator.SettingsGeneral_Title,
            s00proPage.CompanionSettingsPage => Translator.CompanionSettings_Title,
            s00proPage.VoiceControlSettingsPage => Translator.VoiceControlSettings_Title,
            s00proPage.VoiceBrainPage => Translator.VoiceBrain_Title,
            s00proPage.MailClassificationPage => Translator.s00proIntelligence_MailClassification_Title,
            s00proPage.MailPreferencesPage => Translator.SettingsMailPreferences_Title,
            s00proPage.BackupRestorePage => Translator.SettingsBackupRestore_Title,
            s00proPage.CalendarSettingsPage => Translator.CalendarSettings_Preferences_Title,
            s00proPage.CalendarRenderingSettingsPage => Translator.CalendarSettings_Rendering_Title,
            s00proPage.CalendarPreferenceSettingsPage => Translator.CalendarSettings_Preferences_Title,
            s00proPage.ContactsPreferenceSettingsPage => Translator.PeopleSettings_Title,
            s00proPage.ToDoPreferenceSettingsPage => Translator.ToDoSettings_Title,
            s00proPage.SignatureAndEncryptionPage => Translator.SettingsSignatureAndEncryption_Title,
            s00proPage.KeyboardShortcutsPage => Translator.Settings_KeyboardShortcuts_Title,
            s00proPage.StoragePage => Translator.SettingsStorage_Title,
            s00proPage.EmailTemplatesPage => Translator.SettingsEmailTemplates_Title,
            s00proPage.CreateEmailTemplatePage => Translator.SettingsEmailTemplates_Title,
            _ => GetInfo(pageType).Title
        };

    public static s00proPage GetRootPage(s00proPage pageType)
        => pageType switch
        {
            s00proPage.AccountManagementPage => s00proPage.ManageAccountsPage,
            s00proPage.AccountDetailsPage => s00proPage.ManageAccountsPage,
            s00proPage.MergedAccountDetailsPage => s00proPage.ManageAccountsPage,
            s00proPage.AliasManagementPage => s00proPage.ManageAccountsPage,
            s00proPage.FolderCustomizationPage => s00proPage.ManageAccountsPage,
            s00proPage.MailCategoryManagementPage => s00proPage.ManageAccountsPage,
            s00proPage.MailFiltersPage => s00proPage.ManageAccountsPage,
            s00proPage.MailFilterEditorPage => s00proPage.ManageAccountsPage,
            s00proPage.SignatureManagementPage => s00proPage.ManageAccountsPage,
            s00proPage.ImapCalDavSettingsPage => s00proPage.ManageAccountsPage,
            s00proPage.AccountUnreadBadgePage => s00proPage.UnreadBadgeSettingsPage,
            s00proPage.ReaderActionsPage => s00proPage.ReadComposePanePage,
            s00proPage.ProviderSelectionPage => s00proPage.ManageAccountsPage,
            s00proPage.SpecialImapCredentialsPage => s00proPage.ManageAccountsPage,
            s00proPage.AccountSetupProgressPage => s00proPage.ManageAccountsPage,
            s00proPage.CreateEmailTemplatePage => s00proPage.EmailTemplatesPage,
            s00proPage.ApplicationThemeGalleryPage => s00proPage.PersonalizationPage,
            s00proPage.ApplicationThemeEditorPage => s00proPage.PersonalizationPage,
            s00proPage.RemoteContentRulesPage => s00proPage.PrivacySecurityPage,
            s00proPage.VoiceControlSettingsPage => s00proPage.SettingsPage,
            s00proPage.VoiceBrainPage => s00proPage.SettingsPage,
            s00proPage.MailClassificationPage => s00proPage.SettingsPage,
            s00proPage.CalendarSettingsPage => s00proPage.CalendarPreferenceSettingsPage,
            s00proPage.CalendarAccountSettingsPage => s00proPage.CalendarPreferenceSettingsPage,
            _ => pageType
        };

    private static int CalculateSearchScore(SettingsNavigationItemInfo item, string normalizedQuery, IReadOnlyList<string> queryTerms)
    {
        var title = NormalizeSearchText(item.Title);
        var description = NormalizeSearchText(item.Description);
        var keywords = NormalizeSearchText(item.SearchKeywords);
        var combinedText = string.Join(' ', new[] { title, description, keywords }.Where(text => !string.IsNullOrWhiteSpace(text)));

        if (!combinedText.Contains(normalizedQuery, StringComparison.Ordinal) &&
            !queryTerms.All(term => combinedText.Contains(term, StringComparison.Ordinal)))
        {
            return 0;
        }

        var score = 0;

        if (title.StartsWith(normalizedQuery, StringComparison.Ordinal))
            score += 500;
        else if (title.Contains(normalizedQuery, StringComparison.Ordinal))
            score += 360;

        if (keywords.Contains(normalizedQuery, StringComparison.Ordinal))
            score += 280;

        if (description.Contains(normalizedQuery, StringComparison.Ordinal))
            score += 180;

        foreach (var term in queryTerms)
        {
            if (title.Contains(term, StringComparison.Ordinal))
                score += 70;

            if (keywords.Contains(term, StringComparison.Ordinal))
                score += 50;

            if (description.Contains(term, StringComparison.Ordinal))
                score += 30;
        }

        return score;
    }

    private static string NormalizeSearchText(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var sanitized = value
            .ToLowerInvariant()
            .Select(character => char.IsLetterOrDigit(character) ? character : ' ')
            .ToArray();

        return string.Join(' ', new string(sanitized).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
