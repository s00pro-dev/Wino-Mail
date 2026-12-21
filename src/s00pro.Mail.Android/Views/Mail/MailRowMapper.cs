using Android.Graphics;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.Controls.Android.MailList;
using s00pro.Mail.Controls.Core;
using s00pro.Mail.ViewModels.Collections;
using s00pro.Mail.ViewModels.Data;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Views.Mail;

/// <summary>
/// Maps projected mail rows into the ViewModel-free <see cref="s00proMailRowModel"/> drawn by <c>s00proMailRowView</c> (the
/// UIKit and Mac MailRowMapper twin). Text, dates and aggregation come from the shared <see cref="MailRowPresentation"/>;
/// this adds Android colours and the density. Phones have no density option and use Medium rows;
/// tablets (expanded width) follow the density preference, as on Windows and iPad.
/// </summary>
public static class MailRowMapper
{
    public const s00proMailRowDensity PhoneDensity = s00proMailRowDensity.Medium;

    public static s00proMailRowModel? TryMap(MailListRow row, IPreferencesService preferences, bool showAccountColor, s00proMailRowDensity density)
    {
        if (MailRowPresentation.Describe(row, preferences.MailTimeFormatPreference) is not { } content) return null;
        return new s00proMailRowModel
        {
            Kind = content.Kind,
            Sender = content.Sender,
            SenderAddress = content.SenderAddress,
            Subject = content.Subject,
            Preview = content.Preview,
            DateText = content.DateText,
            AccessibleDateText = content.AccessibleDateText,
            IsUnread = content.IsUnread,
            IsFlagged = content.IsFlagged,
            IsPinned = content.IsPinned,
            IsDraft = content.IsDraft,
            IsBusy = content.IsBusy,
            HasAttachments = content.HasAttachments,
            Tiles = MailRowPresentation.HasTiles(row) ? Tiles(MailRowPresentation.Leaves(row)) : Array.Empty<s00proMailRowTile>(),
            Density = density,
            ThreadCount = content.ThreadCount,
            IsThreadExpanded = content.IsThreadExpanded,
            AccountColor = showAccountColor ? s00proColors.FromHexString(content.AccountColorHex) : null,
            AccountNickname = content.AccountNickname,
            NicknamePosition = preferences.AccountNicknamePosition,
            ShowPicture = preferences.IsShowSenderPicturesEnabled,
            ShowPreview = preferences.IsShowPreviewEnabled,
            DraftLabel = Translator.Draft,
            AccessibilityText = content.AccessibilityText
        };
    }

    private static List<s00proMailRowTile> Tiles(MailItemViewModel[] leaves)
    {
        var tiles = new List<s00proMailRowTile>();
        foreach (var category in leaves.SelectMany(static leaf => leaf.Categories).Where(static category => category is not null).DistinctBy(static category => category.Id))
            tiles.Add(new s00proMailRowTile(category.Name ?? string.Empty, null, s00proColors.FromHexString(category.BackgroundColorHex), s00proColors.FromHexString(category.TextColorHex), false));
        foreach (var tile in leaves.Where(static leaf => leaf.HasRowIntelligenceTiles).SelectMany(static leaf => leaf.RowIntelligenceTiles).DistinctBy(static tile => tile.Text + tile.Glyph))
            tiles.Add(new s00proMailRowTile(tile.Text ?? string.Empty, tile.Glyph, null, null, true, tile.IsWarning, tile.AccessibleText));
        return tiles;
    }

    public static string GroupTitle(object? key) => key is null ? string.Empty : MailRowPresentation.GroupTitle(key);
}
