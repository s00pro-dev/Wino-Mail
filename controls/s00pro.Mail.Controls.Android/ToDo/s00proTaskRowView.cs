using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Views;
using Android.Widget;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Controls.Core.ToDo;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.ToDo;

/// <summary>
/// A task in the To Do list (UIKit <c>s00proTaskRowCell</c>, AppKit <c>s00proTaskCardView</c>; canvas Material pass ToDo):
/// the round check, the title (body-large; struck through and dimmed when completed) over the supporting line (list in
/// its colour, due text in red when overdue, My Day, steps, a note glyph), and the importance star button. The check
/// and the star raise <see cref="CompletionToggled"/> and <see cref="ImportanceToggled"/>; the row itself is clickable.
/// Sizes come from the s00pro_tasks_* tokens; content from the shared <see cref="s00proTaskRowModel"/>.
/// </summary>
public class s00proTaskRowView : LinearLayout
{
    private readonly s00proRoundCheckbox _check;
    private readonly TextView _title;
    private readonly TextView _meta;
    private readonly s00proIconView _star;
    private s00proTaskRowModel _model = new();
    private bool _isRowSelected;

    public s00proTaskRowView(Context context) : base(context)
    {
        Orientation = Orientation.Horizontal;
        SetGravity(GravityFlags.CenterVertical);
        SetMinimumHeight(s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_row_min_height));
        // The check's 48 dp touch target overlaps the row padding, so the drawn circle sits 16 dp in, as drawn.
        int touchInset = (s00proTokens.Px(context, Resource.Dimension.s00pro_size_touch_large) - s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_check)) / 2;
        SetPaddingRelative(s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_row_padding_horizontal) - touchInset,
            s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_row_padding_vertical),
            s00proTokens.Px(context, Resource.Dimension.s00pro_space_s),
            s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_row_padding_vertical));

        _check = new s00proRoundCheckbox(context, Resource.Dimension.s00pro_tasks_check);
        _check.Toggled += (_, _) => CompletionToggled?.Invoke(this, EventArgs.Empty);
        AddView(_check, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));

        var text = new LinearLayout(context) { Orientation = Orientation.Vertical };
        _title = s00proTokens.Style(new TextView(context), s00proTextStyle.ItemTitle);
        _title.SetTextSize(global::Android.Util.ComplexUnitType.Px, s00proTokens.PxF(context, Resource.Dimension.s00pro_tasks_title_text));
        _title.SetMaxLines(2);
        _title.Ellipsize = TextUtils.TruncateAt.End;
        _meta = s00proTokens.Style(new TextView(context), s00proTextStyle.Caption);
        _meta.SetTextSize(global::Android.Util.ComplexUnitType.Px, s00proTokens.PxF(context, Resource.Dimension.s00pro_tasks_meta_text));
        _meta.SetMaxLines(1);
        _meta.Ellipsize = TextUtils.TruncateAt.End;
        text.AddView(_title);
        text.AddView(_meta);
        AddView(text, new LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1)
        {
            MarginStart = s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_row_gap) - touchInset
        });

        _star = new s00proIconView(context)
        {
            GlyphSize = s00proTokens.Dp(context, Resource.Dimension.s00pro_tasks_star_glyph),
            Clickable = true,
            Focusable = true,
            ImportantForAccessibility = ImportantForAccessibility.Yes
        };
        _star.Background = AndroidX.Core.Content.ContextCompat.GetDrawable(context, Attribute(context, global::Android.Resource.Attribute.SelectableItemBackgroundBorderless));
        _star.Click += (_, _) => { if (_model.IsEditable) ImportanceToggled?.Invoke(this, EventArgs.Empty); };
        int star = s00proTokens.Px(context, Resource.Dimension.s00pro_tasks_star_button);
        AddView(_star, new LayoutParams(star, star));

        Clickable = true;
        Focusable = true;
        Background = AndroidX.Core.Content.ContextCompat.GetDrawable(context, Attribute(context, global::Android.Resource.Attribute.SelectableItemBackground));
    }

    /// <summary>The round check was tapped.</summary>
    public event EventHandler? CompletionToggled;

    /// <summary>The star was tapped.</summary>
    public event EventHandler? ImportanceToggled;

    private static int Attribute(Context context, int attribute)
    {
        var value = new global::Android.Util.TypedValue();
        context.Theme?.ResolveAttribute(attribute, value, true);
        return value.ResourceId;
    }

    public void Apply(s00proTaskRowModel model)
    {
        _model = model;
        var context = this.RequireContext();
        _check.Checked = model.IsCompleted;
        _check.Enabled = model.IsEditable;
        _check.Label = model.CompletionActionText;

        _title.Text = model.Title;
        _title.SetTextColor(model.IsCompleted ? s00proColors.TertiaryText(context) : s00proColors.PrimaryText(context));
        _title.PaintFlags = model.IsCompleted ? _title.PaintFlags | PaintFlags.StrikeThruText : _title.PaintFlags & ~PaintFlags.StrikeThruText;

        var meta = new SpannableStringBuilder();
        void Segment(string text, Color? color)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (meta.Length() > 0) meta.Append(" · ");
            int start = meta.Length();
            meta.Append(text);
            if (color is { } tint) meta.SetSpan(new global::Android.Text.Style.ForegroundColorSpan(tint), start, meta.Length(), SpanTypes.ExclusiveExclusive);
        }
        Segment(model.ListName ?? string.Empty, s00proColors.FromHexString(model.ListColorHex));
        Segment(model.DueText, model.IsOverdue ? s00proColors.Critical(context) : null);
        if (model.IsInMyDay) Segment(model.MyDayText, null);
        Segment(model.StepSummary, null);
        if (model.HasNote)
        {
            if (meta.Length() > 0) meta.Append(" · ");
            meta.Append(s00proIcons.WithGlyph(s00proIconGlyph.Note, string.Empty, s00proIcons.Mono(context)));
        }
        _meta.TextFormatted = meta;
        _meta.Visibility = meta.Length() == 0 ? ViewStates.Gone : ViewStates.Visible;

        _star.Icon = model.IsImportant ? s00proIconGlyph.StarFilled : s00proIconGlyph.Star;
        _star.SetTextColor(model.IsImportant ? s00proColors.AccentText(context) : s00proColors.SecondaryText(context));
        _star.ContentDescription = model.ImportanceActionText;
        _star.Visibility = model.IsEditable || model.IsImportant ? ViewStates.Visible : ViewStates.Invisible;
        ContentDescription = meta.Length() == 0 ? model.Title : $"{model.Title}, {meta}";
    }

    /// <summary>The open task (list beside the detail): the s00pro selection fill.</summary>
    public bool IsRowSelected
    {
        get => _isRowSelected;
        set
        {
            if (_isRowSelected == value) return;
            _isRowSelected = value;
            Selected = value;
            var context = this.RequireContext();
            if (value) SetBackgroundColor(s00proColors.SelectedFill(context));
            else Background = AndroidX.Core.Content.ContextCompat.GetDrawable(context, Attribute(context, global::Android.Resource.Attribute.SelectableItemBackground));
        }
    }
}
