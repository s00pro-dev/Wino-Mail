#nullable enable
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Presentation;

/// <summary>Titles and s00proIcons glyphs for mail operations in menus, toolbars and swipe actions.</summary>
public static class MailOperationDisplay
{
    /// <summary>The translated command title; empty for operations without a visible title.</summary>
    public static string GetTitle(MailOperation operation) => operation switch
    {
        MailOperation.Archive => Translator.MailOperation_Archive,
        MailOperation.UnArchive => Translator.MailOperation_Unarchive,
        MailOperation.SoftDelete or MailOperation.HardDelete => Translator.MailOperation_Delete,
        MailOperation.Move => Translator.MailOperation_Move,
        MailOperation.MoveToJunk => Translator.MailOperation_MarkAsJunk,
        MailOperation.MoveToFocused => Translator.MailOperation_MoveFocused,
        MailOperation.MoveToOther => Translator.MailOperation_MoveOther,
        MailOperation.AlwaysMoveToOther => Translator.MailOperation_AlwaysMoveOther,
        MailOperation.AlwaysMoveToFocused => Translator.MailOperation_AlwaysMoveFocused,
        MailOperation.SetFlag => Translator.MailOperation_SetFlag,
        MailOperation.ClearFlag => Translator.MailOperation_ClearFlag,
        MailOperation.MarkAsRead => Translator.MailOperation_MarkAsRead,
        MailOperation.MarkAsUnread => Translator.MailOperation_MarkAsUnread,
        MailOperation.MarkAsNotJunk => Translator.MailOperation_MarkNotJunk,
        MailOperation.Ignore => Translator.MailOperation_Ignore,
        MailOperation.Reply => Translator.MailOperation_Reply,
        MailOperation.ReplyAll => Translator.MailOperation_ReplyAll,
        MailOperation.Forward => Translator.MailOperation_Forward,
        MailOperation.Zoom => Translator.MailOperation_Zoom,
        MailOperation.SaveAs => Translator.MailOperation_SaveAs,
        MailOperation.SaveAsPdf => Translator.Buttons_PDF,
        MailOperation.SaveAsEml => Translator.Buttons_EML,
        MailOperation.Find => Translator.MailOperation_Find,
        MailOperation.Print => Translator.MailOperation_Print,
        MailOperation.ViewMessageSource => Translator.MailOperation_ViewMessageSource,
        MailOperation.RetryDraftUpload => Translator.Draft_RetryUpload,
        MailOperation.Navigate => Translator.MailOperation_Navigate,
        _ => string.Empty
    };

    /// <summary>The operation's glyph; <see cref="s00proIconGlyph.None"/> when it has none.</summary>
    public static s00proIconGlyph GetGlyph(MailOperation operation) => operation switch
    {
        MailOperation.Archive => s00proIconGlyph.Archive,
        MailOperation.UnArchive => s00proIconGlyph.UnArchive,
        MailOperation.SoftDelete or MailOperation.HardDelete => s00proIconGlyph.Delete,
        MailOperation.Move => s00proIconGlyph.Move,
        MailOperation.MoveToJunk or MailOperation.MarkAsNotJunk => s00proIconGlyph.Blocked,
        MailOperation.SetFlag => s00proIconGlyph.Flag,
        MailOperation.ClearFlag => s00proIconGlyph.ClearFlag,
        MailOperation.MarkAsRead => s00proIconGlyph.MarkRead,
        MailOperation.MarkAsUnread => s00proIconGlyph.MarkUnread,
        MailOperation.Ignore => s00proIconGlyph.Ignore,
        MailOperation.Reply => s00proIconGlyph.Reply,
        MailOperation.ReplyAll => s00proIconGlyph.ReplyAll,
        MailOperation.Forward => s00proIconGlyph.Forward,
        MailOperation.Zoom => s00proIconGlyph.Zoom,
        MailOperation.SaveAs or MailOperation.SaveAsPdf => s00proIconGlyph.Save,
        MailOperation.SaveAsEml or MailOperation.ViewMessageSource => s00proIconGlyph.ViewMessageSource,
        MailOperation.Print => s00proIconGlyph.Print,
        MailOperation.Find => s00proIconGlyph.Find,
        MailOperation.DarkEditor => s00proIconGlyph.DarkEditor,
        MailOperation.LightEditor => s00proIconGlyph.LightEditor,
        MailOperation.RetryDraftUpload => s00proIconGlyph.ArrowClockwise,
        MailOperation.MoveToFocused or MailOperation.AlwaysMoveToFocused => s00proIconGlyph.Important,
        MailOperation.MoveToOther or MailOperation.AlwaysMoveToOther => s00proIconGlyph.Inbox,
        _ => s00proIconGlyph.None
    };
}

/// <summary>Titles, glyphs and the destructive flag for folder context actions.</summary>
public static class FolderOperationDisplay
{
    public static string GetTitle(FolderOperation operation) => operation switch
    {
        FolderOperation.Pin => Translator.FolderOperation_Pin,
        FolderOperation.Unpin => Translator.FolderOperation_Unpin,
        FolderOperation.MarkAllAsRead => Translator.FolderOperation_MarkAllAsRead,
        FolderOperation.DontSync => Translator.FolderOperation_DontSync,
        FolderOperation.Empty => Translator.FolderOperation_Empty,
        FolderOperation.Rename => Translator.FolderOperation_Rename,
        FolderOperation.Delete => Translator.FolderOperation_Delete,
        FolderOperation.Move => Translator.FolderOperation_Move,
        FolderOperation.CreateSubFolder => Translator.FolderOperation_CreateSubFolder,
        _ => string.Empty
    };

    public static s00proIconGlyph GetGlyph(FolderOperation operation) => operation switch
    {
        FolderOperation.Pin => s00proIconGlyph.Pin,
        FolderOperation.Unpin => s00proIconGlyph.UnPin,
        FolderOperation.MarkAllAsRead => s00proIconGlyph.MarkRead,
        FolderOperation.DontSync => s00proIconGlyph.DontSync,
        FolderOperation.Empty => s00proIconGlyph.EmptyFolder,
        FolderOperation.Rename => s00proIconGlyph.Rename,
        FolderOperation.Delete => s00proIconGlyph.Delete,
        FolderOperation.Move => s00proIconGlyph.Forward,
        FolderOperation.TurnOffNotifications => s00proIconGlyph.TurnOfNotifications,
        FolderOperation.CreateSubFolder => s00proIconGlyph.CreateFolder,
        _ => s00proIconGlyph.None
    };

    /// <summary>Delete and Empty remove mail, so both platforms mark them destructive.</summary>
    public static bool IsDestructive(FolderOperation operation) => operation is FolderOperation.Delete or FolderOperation.Empty;

    /// <summary>Actions that open a dialog for more input before they run.</summary>
    public static bool AsksForInput(FolderOperation operation)
        => operation is FolderOperation.Rename or FolderOperation.Move or FolderOperation.CreateSubFolder;
}

/// <summary>Glyphs for special folders in the folder tree, pickers and filter editors.</summary>
public static class SpecialFolderGlyphs
{
    /// <summary>The special folder's glyph; <see cref="s00proIconGlyph.None"/> for regular folders.</summary>
    public static s00proIconGlyph GetGlyph(SpecialFolderType type) => type switch
    {
        SpecialFolderType.Inbox => s00proIconGlyph.SpecialFolderInbox,
        SpecialFolderType.Starred => s00proIconGlyph.SpecialFolderStarred,
        SpecialFolderType.Important => s00proIconGlyph.SpecialFolderImportant,
        SpecialFolderType.Sent => s00proIconGlyph.SpecialFolderSent,
        SpecialFolderType.Draft => s00proIconGlyph.SpecialFolderDraft,
        SpecialFolderType.Archive => s00proIconGlyph.SpecialFolderArchive,
        SpecialFolderType.Deleted => s00proIconGlyph.SpecialFolderDeleted,
        SpecialFolderType.Junk => s00proIconGlyph.SpecialFolderJunk,
        SpecialFolderType.Chat => s00proIconGlyph.SpecialFolderChat,
        SpecialFolderType.Category => s00proIconGlyph.SpecialFolderCategory,
        SpecialFolderType.Unread => s00proIconGlyph.SpecialFolderUnread,
        SpecialFolderType.Forums => s00proIconGlyph.SpecialFolderForums,
        SpecialFolderType.Updates => s00proIconGlyph.SpecialFolderUpdated,
        SpecialFolderType.Personal => s00proIconGlyph.SpecialFolderPersonal,
        SpecialFolderType.Promotions => s00proIconGlyph.SpecialFolderPromotions,
        SpecialFolderType.Social => s00proIconGlyph.SpecialFolderSocial,
        SpecialFolderType.Other => s00proIconGlyph.SpecialFolderOther,
        SpecialFolderType.More => s00proIconGlyph.SpecialFolderMore,
        _ => s00proIconGlyph.None
    };

    /// <summary>The special folder's glyph, or the plain folder glyph for regular folders.</summary>
    public static s00proIconGlyph GetGlyphOrFolder(SpecialFolderType type)
        => GetGlyph(type) is var glyph && glyph != s00proIconGlyph.None ? glyph : s00proIconGlyph.Folder;
}

/// <summary>Brand glyphs for mail providers.</summary>
public static class MailProviderGlyphs
{
    /// <summary>
    /// The provider's brand glyph. Catalog IMAP providers have a glyph named after their enum member
    /// (Gmx, Proton, ...); unknown ones use the IMAP glyph. <see cref="s00proIconGlyph.None"/> for an
    /// unknown provider type.
    /// </summary>
    public static s00proIconGlyph GetGlyph(MailProviderType providerType, SpecialImapProvider specialImapProvider)
    {
        if (specialImapProvider == SpecialImapProvider.None)
        {
            return providerType switch
            {
                MailProviderType.Outlook => s00proIconGlyph.Microsoft,
                MailProviderType.Gmail => s00proIconGlyph.Google,
                MailProviderType.IMAP4 => s00proIconGlyph.IMAP,
                _ => s00proIconGlyph.None,
            };
        }

        return specialImapProvider switch
        {
            SpecialImapProvider.iCloud => s00proIconGlyph.Apple,
            SpecialImapProvider.Yahoo => s00proIconGlyph.Yahoo,
            _ => System.Enum.TryParse<s00proIconGlyph>(specialImapProvider.ToString(), out var brandGlyph)
                ? brandGlyph
                : s00proIconGlyph.IMAP,
        };
    }
}
