using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Calendar;
using s00pro.Mail.Controls.Core.AccountIcon;

namespace s00pro.Presentation.Controls;

/// <summary>One segment of the mode switcher card: its mode, regular and selected (filled) glyph, title and shortcut.</summary>
public sealed record s00proModeSegment(s00proApplicationMode Mode, s00proIconGlyph Regular, s00proIconGlyph Filled, string Title, string Shortcut);

/// <summary>
/// The segments of the Windows AppModeFooterSwitcherControl in desktop order (Mail, Calendar, Contacts, To Do,
/// Settings), shared by the AppKit footer and the iPad sidebar card.
/// </summary>
public static class s00proModeSegments
{
    /// <summary>The four app modes and Settings, as on Windows and the Mac.</summary>
    public static IReadOnlyList<s00proModeSegment> All { get; } = (s00proModeSegment[])
    [
        new(s00proApplicationMode.Mail, s00proIconGlyph.Mail, s00proIconGlyph.MailFilled, Translator.KeyboardShortcuts_ModeMail, "⌘1"),
        new(s00proApplicationMode.Calendar, s00proIconGlyph.Calendar, s00proIconGlyph.CalendarFilled, Translator.KeyboardShortcuts_ModeCalendar, "⌘2"),
        new(s00proApplicationMode.Contacts, s00proIconGlyph.People, s00proIconGlyph.PeopleFilled, Translator.ContactsPage_Title, "⌘3"),
        new(s00proApplicationMode.Tasks, s00proIconGlyph.CheckmarkCircle, s00proIconGlyph.CheckmarkCircleFilled, Translator.ToDoPage_Title, "⌘4"),
        new(s00proApplicationMode.Settings, s00proIconGlyph.Settings, s00proIconGlyph.SettingsFilled, Translator.MenuSettings, "⌘,")
    ];

    /// <summary>The four app modes without Settings (iOS and iPadOS never show Settings as a mode).</summary>
    public static IReadOnlyList<s00proModeSegment> AppModes { get; } = All.Where(segment => segment.Mode != s00proApplicationMode.Settings).ToArray();
}

/// <summary>Provider glyphs of the account icon (Windows AccountIconGlyphs).</summary>
public static class s00proAccountIconGlyphs
{
    /// <summary>A tinted icon uses the mono twins of the brand logos.</summary>
    public static s00proIconGlyph ProviderGlyph(AccountIconProvider provider, bool isTinted) => provider switch
    {
        AccountIconProvider.Microsoft => isTinted ? s00proIconGlyph.MicrosoftMono : s00proIconGlyph.Microsoft,
        AccountIconProvider.Google => isTinted ? s00proIconGlyph.GoogleMono : s00proIconGlyph.Google,
        AccountIconProvider.ICloud => s00proIconGlyph.Apple,
        AccountIconProvider.Yahoo => s00proIconGlyph.Yahoo,
        _ => s00proIconGlyph.IMAP,
    };
}

/// <summary>The look of a calendar event tile (Windows CalendarItemControl).</summary>
public static class s00proCalendarTileAppearance
{
    public const double StripeWidth = 3;
    public const double CornerRadius = 2;
    public const double GlyphSize = 12;
    public const double GlyphSpacing = 6;

    /// <summary>The "show as" stripe colour as 0xRRGGBB (Windows ShowAs stripe templates).</summary>
    public static uint StripeColor(CalendarItemShowAs showAs) => showAs switch
    {
        CalendarItemShowAs.Free => 0x4CAF50,
        CalendarItemShowAs.Tentative => 0xFFC107,
        CalendarItemShowAs.OutOfOffice => 0x9C27B0,
        CalendarItemShowAs.WorkingElsewhere => 0x2196F3,
        _ => 0xF44336
    };

    /// <summary>Fill opacity: ghosts 0.2, busy tiles 0.55, multi-day month bars opaque, others 0.9; hover adds 0.08.</summary>
    public static double FillOpacity(CalendarPlacementKind kind, bool isBusy, bool isMultiDay, bool isHovered)
    {
        bool ghost = kind == CalendarPlacementKind.MultiDayGhost;
        double opacity = ghost ? 0.2 : isBusy ? 0.55 : kind == CalendarPlacementKind.MonthCell && isMultiDay ? 1 : 0.9;
        return isHovered && !ghost ? Math.Min(1, opacity + 0.08) : opacity;
    }

    /// <summary>Width the trailing repeat and multi-day glyphs take, including their gap to the text.</summary>
    public static double GlyphColumnWidth(bool isRecurring, bool isMultiDay)
    {
        int count = (isRecurring ? 1 : 0) + (isMultiDay ? 1 : 0);
        return count == 0 ? 0 : count * GlyphSize + (count - 1) * GlyphSpacing + 4;
    }

    /// <summary>Title point size: 11 on short month bars, 12 on month cells, 13 elsewhere.</summary>
    public static double TitleFontSize(CalendarPlacementKind kind, bool isMultiDay, double height)
    {
        bool compact = kind is CalendarPlacementKind.AllDay or CalendarPlacementKind.MonthCell;
        if (kind == CalendarPlacementKind.MonthCell && height < 24) return 11;
        return kind == CalendarPlacementKind.MonthCell && !isMultiDay && !compact ? 12 : 13;
    }

    /// <summary>All-day and month tiles centre one line; timed tiles stack title, time and location from the top.</summary>
    public static bool IsSingleLine(CalendarPlacementKind kind) => kind is CalendarPlacementKind.AllDay or CalendarPlacementKind.MonthCell;

    /// <summary>Timed tiles show the time and location lines from this height on.</summary>
    public const double DetailLinesMinHeight = 52;
}

/// <summary>Rules of the contact list rows.</summary>
public static class s00proContactRowRules
{
    /// <summary>The contact ViewModel properties whose change re-reads the row (null or empty means every property).</summary>
    public static bool RefreshesRow(string? propertyName)
        => propertyName is null or "" or "IsFavorite" or "Name" or "SecondaryValue" or "Categories" or "ContactPictureFileId" or "SourceContact";
}
