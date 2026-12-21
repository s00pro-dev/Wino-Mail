using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Views;
using Android.Widget;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Controls.Android.Common;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.Contacts;

/// <summary>What a <see cref="s00proContactRowView"/> shows (the UIKit s00proContactRowModel without category chips).</summary>
public sealed record s00proContactRowModel(string Name, string Secondary, string? ColorKey, Bitmap? Picture, bool IsFavorite);

/// <summary>
/// A contact in the indexed list (UIKit <c>s00proContactRowCell</c>; canvas Material pass Contacts): a Material 3
/// one-avatar list item of 64 dp with the 40 dp picture or initials, the name (body-large) and the primary address or
/// number (body-medium), and a small star for favourites. The row draws the selection fill when it is the open contact
/// (list beside the card). Sizes come from the s00pro_people_* tokens.
/// </summary>
public class s00proContactRowView : LinearLayout
{
    private readonly s00proContactPicture _avatar;
    private readonly TextView _name;
    private readonly TextView _secondary;
    private readonly s00proIconView _star;
    private bool _isRowSelected;

    public s00proContactRowView(Context context) : base(context)
    {
        Orientation = Orientation.Horizontal;
        SetGravity(GravityFlags.CenterVertical);
        SetMinimumHeight(s00proTokens.Px(context, Resource.Dimension.s00pro_people_row_height));
        s00proTokens.Pad(this, Resource.Dimension.s00pro_people_row_padding, 0, Resource.Dimension.s00pro_people_row_padding, 0);
        _avatar = new s00proContactPicture(context) { Size = s00proTokens.Dp(context, Resource.Dimension.s00pro_people_avatar) };
        AddView(_avatar, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));

        var text = new LinearLayout(context) { Orientation = Orientation.Vertical };
        _name = Line(context, s00proTextStyle.ItemTitle);
        _secondary = Line(context, s00proTextStyle.ItemSupporting);
        text.AddView(_name);
        text.AddView(_secondary);
        AddView(text, new LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1) { MarginStart = s00proTokens.Px(context, Resource.Dimension.s00pro_people_row_gap) });

        _star = new s00proIconView(context) { Icon = s00proIconGlyph.StarFilled, GlyphSize = s00proTokens.Dp(context, Resource.Dimension.s00pro_people_row_star), Visibility = ViewStates.Gone };
        _star.SetTextColor(s00proColors.Caution(context));
        AddView(_star, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginStart = s00proTokens.Px(context, Resource.Dimension.s00pro_space_s) });

        Clickable = true;
        Focusable = true;
        Background = AndroidX.Core.Content.ContextCompat.GetDrawable(context, Ripple(context));
    }

    private static TextView Line(Context context, s00proTextStyle style)
    {
        var view = s00proTokens.Style(new TextView(context), style);
        view.SetMaxLines(1);
        view.Ellipsize = TextUtils.TruncateAt.End;
        return view;
    }

    private static int Ripple(Context context)
    {
        var value = new global::Android.Util.TypedValue();
        context.Theme?.ResolveAttribute(global::Android.Resource.Attribute.SelectableItemBackground, value, true);
        return value.ResourceId;
    }

    public void Apply(s00proContactRowModel model)
    {
        _avatar.SetIdentity(model.Name, model.ColorKey ?? model.Name);
        _avatar.Image = model.Picture;
        _name.Text = model.Name;
        _secondary.Text = model.Secondary;
        _secondary.Visibility = string.IsNullOrWhiteSpace(model.Secondary) ? ViewStates.Gone : ViewStates.Visible;
        _star.Visibility = model.IsFavorite ? ViewStates.Visible : ViewStates.Gone;
        ContentDescription = string.IsNullOrWhiteSpace(model.Secondary) ? model.Name : $"{model.Name}, {model.Secondary}";
    }

    /// <summary>The open contact (list beside the card): the s00pro selection fill.</summary>
    public bool IsRowSelected
    {
        get => _isRowSelected;
        set
        {
            if (_isRowSelected == value) return;
            _isRowSelected = value;
            Selected = value;
            if (Context is { } context) SetBackgroundColor(value ? s00proColors.SelectedFill(context) : Color.Transparent);
            if (!value && Context is { } plain) Background = AndroidX.Core.Content.ContextCompat.GetDrawable(plain, Ripple(plain));
        }
    }
}
