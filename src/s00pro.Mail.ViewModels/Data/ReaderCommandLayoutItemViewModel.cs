using System;
using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Reader;

namespace s00pro.Mail.ViewModels.Data;

/// <summary>
/// One reorderable action on the Reader actions page.
/// </summary>
public partial class ReaderCommandLayoutItemViewModel : ObservableObject
{
    private ReaderCommandLayoutItemViewModel(ReaderCommandAction action,
                                             string title,
                                             s00proIconGlyph icon,
                                             s00proIconGlyph secondIcon = s00proIconGlyph.None)
    {
        Action = action;
        Title = title;
        Icon = icon;
        SecondIcon = secondIcon;
    }

    public ReaderCommandAction Action { get; }
    public string Title { get; }
    public s00proIconGlyph Icon { get; }
    public s00proIconGlyph SecondIcon { get; }
    public bool HasSecondIcon => SecondIcon != s00proIconGlyph.None;
    public string VisibilityAutomationName => string.Format(Translator.ReaderActions_ShowInBarFormat, Title);

    [ObservableProperty]
    public partial bool IsVisible { get; set; }

    public ReaderCommandLayoutEntry ToEntry() => new(Action, IsVisible);

    public static ReaderCommandLayoutItemViewModel Create(ReaderCommandLayoutEntry entry)
    {
        var item = entry.Action switch
        {
            ReaderCommandAction.PopOut => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.Buttons_PopOut, s00proIconGlyph.OpenInNewWindow),
            ReaderCommandAction.EditorTheme => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.ReaderActions_ThemeToggle, s00proIconGlyph.DarkEditor, s00proIconGlyph.LightEditor),
            ReaderCommandAction.Reply => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_Reply, s00proIconGlyph.Reply),
            ReaderCommandAction.ReplyAll => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_ReplyAll, s00proIconGlyph.ReplyAll),
            ReaderCommandAction.Forward => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_Forward, s00proIconGlyph.Forward),
            ReaderCommandAction.Archive => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.ReaderActions_ArchiveToggle, s00proIconGlyph.Archive, s00proIconGlyph.UnArchive),
            ReaderCommandAction.Delete => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_Delete, s00proIconGlyph.Delete),
            ReaderCommandAction.Flag => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.ReaderActions_FlagToggle, s00proIconGlyph.Flag, s00proIconGlyph.ClearFlag),
            ReaderCommandAction.ReadState => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.ReaderActions_ReadToggle, s00proIconGlyph.MarkRead, s00proIconGlyph.MarkUnread),
            ReaderCommandAction.ReaderView => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.Reader_ReaderView, s00proIconGlyph.Document),
            ReaderCommandAction.SaveAs => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_SaveAs, s00proIconGlyph.Save),
            ReaderCommandAction.Print => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_Print, s00proIconGlyph.Print),
            ReaderCommandAction.ViewMessageSource => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.MailOperation_ViewMessageSource, s00proIconGlyph.ViewMessageSource),
            ReaderCommandAction.Junk => new ReaderCommandLayoutItemViewModel(entry.Action, Translator.ReaderActions_JunkToggle, s00proIconGlyph.Blocked),
            _ => throw new ArgumentOutOfRangeException(nameof(entry), entry.Action, null)
        };

        item.IsVisible = entry.IsVisible;
        return item;
    }
}
