using Android.Content;
using Android.Views;
using Android.Widget;
using s00pro.Presentation.Android;
using s00pro.Presentation.Controls;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.Android.Views.Calendar;

/// <summary>
/// One row of the event details and the event editor (canvas Material pass board EventEditor): a leading s00proIcons
/// glyph in a 56 dp gutter, a primary line and an optional supporting line, an optional trailing view, and a ripple when
/// it is tappable. Sizes and text styles are tokens.
/// </summary>
internal sealed class CalendarFormRow : LinearLayout
{
    private readonly s00proIconView _glyph;
    private readonly TextView _text;
    private readonly TextView _supporting;
    private readonly FrameLayout _trailing;

    public CalendarFormRow(Context context, s00proIconGlyph glyph, bool compact = false) : base(context)
    {
        Orientation = Orientation.Horizontal;
        SetGravity(GravityFlags.CenterVertical);
        SetMinimumHeight(s00proTokens.Px(context, compact ? Resource.Dimension.s00pro_calendar_editor_sub_row_height : Resource.Dimension.s00pro_calendar_editor_row_height));
        int padding = s00proTokens.Px(context, Resource.Dimension.s00pro_space_l);
        SetPadding(padding, s00proTokens.Px(context, Resource.Dimension.s00pro_space_2xs), padding, s00proTokens.Px(context, Resource.Dimension.s00pro_space_2xs));

        _glyph = new s00proIconView(context) { Icon = glyph, GlyphSize = s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_glyph), Gravity = GravityFlags.CenterVertical | GravityFlags.Start, ImportantForAccessibility = ImportantForAccessibility.No };
        _glyph.SetTextColor(s00proColors.SecondaryText(context));
        int gutter = s00proTokens.Px(context, Resource.Dimension.s00pro_calendar_editor_row_indent) - padding;
        AddView(_glyph, new LayoutParams(gutter, ViewGroup.LayoutParams.WrapContent));

        var texts = new LinearLayout(context) { Orientation = Orientation.Vertical };
        _text = s00proTokens.Style(new TextView(context), s00proTextStyle.BodyLarge);
        _supporting = s00proTokens.Style(new TextView(context) { Visibility = ViewStates.Gone }, s00proTextStyle.BodySecondary);
        texts.AddView(_text);
        texts.AddView(_supporting);
        AddView(texts, new LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
        _trailing = new FrameLayout(context) { Visibility = ViewStates.Gone };
        AddView(_trailing, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));
    }

    public string? Text
    {
        get => _text.Text;
        set => _text.Text = value;
    }

    public string? Supporting
    {
        get => _supporting.Text;
        set
        {
            _supporting.Text = value;
            _supporting.Visibility = string.IsNullOrWhiteSpace(value) ? ViewStates.Gone : ViewStates.Visible;
        }
    }

    /// <summary>Placeholder look (secondary text) for rows that invite input ("Add description").</summary>
    public bool IsPlaceholder
    {
        set => _text.SetTextColor(value ? s00proColors.SecondaryText(Context!) : s00proColors.PrimaryText(Context!));
    }

    public s00proIconGlyph Glyph
    {
        set => _glyph.Icon = value;
    }

    /// <summary>Hides the glyph but keeps its gutter (follow-up rows of a group).</summary>
    public bool ShowsGlyph
    {
        set => _glyph.Visibility = value ? ViewStates.Visible : ViewStates.Invisible;
    }

    public void SetTrailing(View? view)
    {
        _trailing.RemoveAllViews();
        if (view is not null) _trailing.AddView(view);
        _trailing.Visibility = view is null ? ViewStates.Gone : ViewStates.Visible;
    }

    /// <summary>Makes the row a button.</summary>
    public void OnTap(Action action)
    {
        SetBackgroundResource(Shell.ShellViews.Ripple(Context!));
        Click += (_, _) => action();
    }

    /// <summary>A full-width divider between groups (the editor's 1 dp rule with 16 dp insets).</summary>
    public static View Divider(Context context)
    {
        var divider = new View(context);
        divider.SetBackgroundColor(s00proTokens.Color(context, Resource.Color.s00pro_calendar_grid_line));
        int inset = s00proTokens.Px(context, Resource.Dimension.s00pro_space_l);
        divider.LayoutParameters = new LayoutParams(ViewGroup.LayoutParams.MatchParent, s00proTokens.Px(context, Resource.Dimension.s00pro_calendar_grid_stroke))
        {
            MarginStart = inset,
            MarginEnd = inset,
            TopMargin = s00proTokens.Px(context, Resource.Dimension.s00pro_space_s),
            BottomMargin = s00proTokens.Px(context, Resource.Dimension.s00pro_space_s)
        };
        return divider;
    }
}
