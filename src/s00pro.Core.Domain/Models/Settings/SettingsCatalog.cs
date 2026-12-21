#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Platform;

namespace s00pro.Core.Domain.Models.Settings;

/// <summary>One row of a Settings page list: a group header (no page) or a page with its Windows title, glyph and description.</summary>
public sealed record SettingsCatalogEntry(string Title, s00proPage? Page, s00proIconGlyph Icon, string Description = "", string Keywords = "")
{
    public bool IsHeader => Page is null;
}

/// <summary>A titled run of Settings rows (a Windows settings pane group); the first group has no title.</summary>
public sealed record SettingsCatalogSection(string? Title, List<SettingsCatalogEntry> Entries);

/// <summary>
/// The Settings page list for the native heads (the Mac sidebar, the iOS and Android root lists). Groups, order,
/// titles and glyphs come from <see cref="SettingsNavigationInfoProvider"/>, the source of the Windows settings pane, so
/// every platform lists the same pages in the same places; visibility follows <see cref="SettingsPageAvailability"/>
/// with the platform's <see cref="IPlatformCapabilities"/> and the s00pro Intelligence entitlement. The shared
/// SettingsCatalogInitializer calls <see cref="Configure"/> at the start of runtime initialization on every head.
/// </summary>
public static class SettingsCatalog
{
    /// <summary>The page a list-detail Settings surface shows when it opens without a request (Windows home grid replaced).</summary>
    public const s00proPage DefaultPage = s00proPage.AppPreferencesPage;

    private static IPlatformCapabilities _capabilities = new PlatformCapabilities();
    private static Func<bool>? _canAccessIntelligence;

    /// <summary>The capabilities the list was configured with (all false until <see cref="Configure"/>).</summary>
    public static IPlatformCapabilities Capabilities => _capabilities;

    /// <summary>Sets the platform rules; <paramref name="canAccessIntelligence"/> is read whenever the list is built.</summary>
    public static void Configure(IPlatformCapabilities capabilities, Func<bool>? canAccessIntelligence)
    {
        _capabilities = capabilities ?? throw new ArgumentNullException(nameof(capabilities));
        _canAccessIntelligence = canAccessIntelligence;
    }

    public static bool CanAccessIntelligence => _canAccessIntelligence?.Invoke() ?? false;

    /// <summary>The Windows home grid is replaced by the list itself; every other page follows the shared availability rule.</summary>
    public static bool IsVisible(s00proPage page)
        => page is not (s00proPage.SettingOptionsPage or s00proPage.SettingsPage)
            && SettingsPageAvailability.IsAvailable(page, _capabilities);

    /// <summary>The list in the Windows pane order, with a header row before each titled group (the Mac sidebar shape).</summary>
    public static List<SettingsCatalogEntry> GetEntries()
    {
        var entries = new List<SettingsCatalogEntry>();
        foreach (var section in GetSections())
        {
            if (section.Title is { } title) entries.Add(new SettingsCatalogEntry(title, null, s00proIconGlyph.None));
            entries.AddRange(section.Entries);
        }
        return entries;
    }

    /// <summary>The list in the Windows pane order: the untitled account rows first, then each titled group. Empty groups are dropped.</summary>
    public static List<SettingsCatalogSection> GetSections()
    {
        var sections = new List<SettingsCatalogSection> { new(null, []) };
        foreach (var item in SettingsNavigationInfoProvider.GetNavigationItems())
        {
            if (item.IsSeparator)
            {
                sections.Add(new SettingsCatalogSection(item.Title, []));
                continue;
            }
            if (item.PageType is not { } page || !IsVisible(page)) continue;
            sections[^1].Entries.Add(Entry(item, page));
        }
        return sections.Where(section => section.Entries.Count > 0).ToList();
    }

    /// <summary>Search results in the shared ranking (title, keywords, description), without headers.</summary>
    public static List<SettingsCatalogEntry> Search(string query)
        => SettingsNavigationInfoProvider.Search(query ?? string.Empty)
            .Where(item => item.PageType is { } page && IsVisible(page))
            .Select(item => Entry(item, item.PageType ?? DefaultPage))
            .ToList();

    /// <summary>The list row a page belongs to. Windows opens the Intelligence sub-pages from the s00pro Intelligence page.</summary>
    public static s00proPage RootPage(s00proPage page) => page switch
    {
        _ => SettingsNavigationInfoProvider.GetRootPage(page)
    };

    public static string Title(s00proPage page)
    {
        if (page is s00proPage.SettingsPage or s00proPage.SettingOptionsPage) return Translator.MenuSettings;
        try { return SettingsNavigationInfoProvider.GetPageTitle(page); }
        catch (InvalidOperationException) { return page.ToString(); }
    }

    /// <summary>The description of a list row: the Windows text, or the platform's wording where Windows names settings it lacks.</summary>
    public static string RootDescription(s00proPage rootPage)
    {
        if (PlatformDescription(rootPage) is { } platform) return platform;
        try { return SettingsNavigationInfoProvider.GetInfo(rootPage).Description ?? string.Empty; }
        catch (InvalidOperationException) { return string.Empty; }
    }

    /// <summary>The Windows page description shown under a page title; sub-pages (account pages, editors) have none of their own.</summary>
    public static string Description(s00proPage page)
    {
        if (page == s00proPage.s00proIntelligenceManagementPage) return Translator.SemanticIndex_PageDescription;
        if (page == s00proPage.IntelligenceCoveragePage) return Translator.SemanticIndex_CoverageEditorPageDescription;
        if (page == s00proPage.RemoteContentRulesPage) return Translator.RemoteContentRules_Description;
        if (page == s00proPage.VoiceBrainPage) return Translator.VoiceBrain_Description;
        if (page == s00proPage.VoiceControlSettingsPage) return Translator.VoiceControlSettings_Description;
        return RootPage(page) == page ? RootDescription(page) : string.Empty;
    }

    /// <summary>The description under a breadcrumb title: the page's own, otherwise its list row's.</summary>
    public static string BreadcrumbDescription(s00proPage page)
        => Description(page) is { Length: > 0 } own ? own : RootDescription(RootPage(page));

    /// <summary>The Windows pane glyph of the page's list row.</summary>
    public static s00proIconGlyph Glyph(s00proPage page)
    {
        try { return SettingsNavigationInfoProvider.GetInfo(RootPage(page)).Icon; }
        catch (InvalidOperationException) { return s00proIconGlyph.Settings; }
    }

    /// <summary>The title of the group that lists the page's row (General, Mail…); null for the untitled account rows.</summary>
    public static string? GroupTitle(s00proPage page)
    {
        var root = RootPage(page);
        string? group = null;
        foreach (var item in SettingsNavigationInfoProvider.GetNavigationItems())
        {
            if (item.IsSeparator) group = item.Title;
            else if (item.PageType == root) return group;
        }
        return null;
    }

    private static SettingsCatalogEntry Entry(SettingsNavigationItemInfo item, s00proPage page)
        => new(item.Title, page, item.Icon, PlatformDescription(page) ?? item.Description ?? string.Empty, item.SearchKeywords ?? string.Empty);

    /// <summary>
    /// Without startup integration or a tray, the General page holds only the display language, so its row uses the
    /// language card's description (iOS and Android).
    /// </summary>
    private static string? PlatformDescription(s00proPage page) => page switch
    {
        s00proPage.AppPreferencesPage when !_capabilities.StartupIntegration && !_capabilities.Tray => Translator.SettingsLanguage_Description,
        _ => null
    };
}
