using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using AndroidX.Core.Content.Resources;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.ViewModels.Attachments;
using s00pro.Presentation.Android;
using TooltipCompat = AndroidX.AppCompat.Widget.TooltipCompat;

namespace s00pro.Mail.Android.Views;

/// <summary>
/// Builds the attachment tile (attachment_tile.xml) that the reader, the composer and the calendar pages share. Android
/// has no system file icons, so the type is a rounded badge with the extension on the shared accent color.
/// </summary>
internal static class AttachmentTiles
{
    public static View Create(Context context, ViewGroup parent, AttachmentViewModelBase attachment, Action? open = null, Action? remove = null, string? removeDescription = null)
    {
        var tile = LayoutInflater.From(context)?.Inflate(Resource.Layout.attachment_tile, parent, false)
            ?? throw new InvalidOperationException("attachment_tile.xml did not inflate.");
        var fileName = attachment.FileName ?? string.Empty;

        ApplyBadge(context, tile.Require<TextView>(Resource.Id.attachment_badge), attachment);
        tile.Require<TextView>(Resource.Id.attachment_name).Text = fileName;
        tile.Require<TextView>(Resource.Id.attachment_details).Text = attachment.DetailsText;
        s00proIcons.Apply(tile.Require<TextView>(Resource.Id.attachment_warning), s00proIconGlyph.Warning, s00proTokens.Dp(context, Resource.Dimension.s00pro_attachment_glyph_warning));
        ApplyWarning(tile, attachment);

        var removeButton = tile.Require<ImageButton>(Resource.Id.attachment_remove);
        if (remove is not null)
        {
            removeButton.Visibility = ViewStates.Visible;
            removeButton.ContentDescription = removeDescription ?? $"{Translator.Buttons_Remove} {fileName}";
            removeButton.SetImageDrawable(s00proIcons.Drawable(context, s00proIconGlyph.Dismiss, s00proTokens.Dp(context, Resource.Dimension.s00pro_attachment_glyph_remove), s00proColors.SecondaryText(context)));
            TooltipCompat.SetTooltipText(removeButton, Translator.Buttons_Remove);
            removeButton.Click += (_, _) => remove();
        }
        else
        {
            tile.SetPaddingRelative(tile.PaddingStart, tile.PaddingTop, s00proTokens.Px(context, Resource.Dimension.s00pro_attachment_tile_padding_end_plain), tile.PaddingBottom);
        }

        if (open is not null)
        {
            tile.Focusable = true;
            tile.Click += (_, _) => open();
        }

        tile.ContentDescription = $"{fileName}, {attachment.DetailsText}";
        return tile;
    }

    /// <summary>Shows or hides the content-type warning (glyph and caution outline) after an inspection finishes.</summary>
    public static void ApplyWarning(View tile, AttachmentViewModelBase attachment)
    {
        if (tile.Context is not { } context) return;
        var warning = tile.Require<TextView>(Resource.Id.attachment_warning);
        warning.Visibility = attachment.HasContentTypeMismatch ? ViewStates.Visible : ViewStates.Gone;
        warning.ContentDescription = attachment.ContentTypeWarningText;

        var outline = new GradientDrawable();
        outline.SetCornerRadius(s00proTokens.PxF(context, Resource.Dimension.s00pro_attachment_tile_radius));
        outline.SetColor(s00proColors.SubtleFill(context));
        outline.SetStroke(s00proTokens.Px(context, Resource.Dimension.s00pro_attachment_tile_stroke), attachment.HasContentTypeMismatch
            ? s00proColors.WithAlpha(s00proColors.Caution(context), WarningStrokeAlpha(context))
            : s00proColors.CardStroke(context));
        tile.Background = outline;
        tile.ClipToOutline = true;
    }

    private static void ApplyBadge(Context context, TextView badge, AttachmentViewModelBase attachment)
    {
        var fill = new GradientDrawable();
        fill.SetCornerRadius(s00proTokens.PxF(context, Resource.Dimension.s00pro_attachment_badge_radius));
        fill.SetColor(s00proColors.Hex(attachment.AccentColor));
        badge.Background = fill;
        badge.SetTextColor(Color.White);

        var label = attachment.FileExtensionLabel;
        if (string.IsNullOrEmpty(label))
            s00proIcons.Apply(badge, s00proIconGlyph.Attachment, s00proTokens.Dp(context, Resource.Dimension.s00pro_attachment_badge_glyph));
        else
            badge.Text = label;
    }

    private static float WarningStrokeAlpha(Context context)
        => context.Resources is { } resources ? ResourcesCompat.GetFloat(resources, Resource.Dimension.s00pro_attachment_tile_warning_stroke_alpha) : 1f;
}
