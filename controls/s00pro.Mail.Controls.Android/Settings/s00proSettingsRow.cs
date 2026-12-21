using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Runtime;
using Android.Text;
using Android.Views;
using Android.Widget;
using AndroidX.Core.Widget;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Controls.Android.Settings;

/// <summary>
/// One settings row (canvas Android SettingsControls "Row kinds"): a Material one-line list item, 56 dp, padding 16 / 12,
/// a 16 sp title, then a 14 sp trailing value (at most 45 % of the row), the inline switch, or a 12 dp chevron. Rows of
/// list items (an account, a category) keep their picture and supporting text. A row follows its
/// <see cref="s00proSettingsCard"/> or <see cref="s00proSettingsExpander"/> (title, value, visibility, enabled state) while it
/// is attached: the sources are descriptions whose controls live with the page's bindings.
/// </summary>
public sealed class s00proSettingsRow : LinearLayout
{
    private readonly FrameLayout _leading;
    private readonly TextView _title;
    private readonly TextView _supporting;
    private readonly TextView _value;
    private readonly FrameLayout _trailing;
    private readonly s00proIconView _chevron;
    private readonly PreDrawListener _preDraw;
    private readonly List<(TextView View, TextWatcher Watcher)> _watched = [];
    private View? _source;
    private bool _inDetail;
    private Action? _tap;
    private int _valueMax = -1;
    private int _titleMode = -1;
    private const int LongValue = 28;
    private bool _syncing;

    public s00proSettingsRow(Context context) : base(context)
    {
        Orientation = Orientation.Horizontal;
        SetGravity(GravityFlags.CenterVertical);
        SetMinimumHeight(s00proTokens.Px(context, Resource.Dimension.s00pro_m3_settings_row_height));
        s00proTokens.Pad(this, Resource.Dimension.s00pro_m3_settings_row_padding_start, Resource.Dimension.s00pro_m3_settings_row_padding_vertical,
            Resource.Dimension.s00pro_m3_settings_row_padding_end, Resource.Dimension.s00pro_m3_settings_row_padding_vertical);
        int gap = s00proTokens.Px(context, Resource.Dimension.s00pro_m3_settings_row_gap);

        _leading = new FrameLayout(context) { Visibility = ViewStates.Gone };
        AddView(_leading, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginEnd = gap });

        var texts = new LinearLayout(context) { Orientation = Orientation.Vertical };
        _title = s00proTokens.Style(new TextView(context), s00proTextStyle.SettingsRowTitle);
        _title.SetMaxLines(2);
        _title.Ellipsize = TextUtils.TruncateAt.End;
        texts.AddView(_title);
        _supporting = s00proTokens.Style(new TextView(context), s00proTextStyle.SettingsRowValue);
        _supporting.SetMaxLines(2);
        _supporting.Ellipsize = TextUtils.TruncateAt.End;
        _supporting.Visibility = ViewStates.Gone;
        texts.AddView(_supporting);
        AddView(texts, new LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));

        _value = s00proTokens.Style(new TextView(context), s00proTextStyle.SettingsRowValue);
        _value.SetSingleLine(true);
        _value.Ellipsize = TextUtils.TruncateAt.End;
        _value.Visibility = ViewStates.Gone;
        AddView(_value, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginStart = gap });

        _trailing = new FrameLayout(context) { Visibility = ViewStates.Gone };
        AddView(_trailing, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginStart = gap });

        _chevron = new s00proIconView(context)
        {
            Icon = s00proIconGlyph.ChevronRight,
            GlyphSize = s00proTokens.Dp(context, Resource.Dimension.s00pro_m3_settings_chevron),
            Visibility = ViewStates.Gone,
            ImportantForAccessibility = ImportantForAccessibility.No
        };
        _chevron.Gravity = GravityFlags.Center;
        AddView(_chevron, new LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginStart = gap / 2 });

        _preDraw = new PreDrawListener(Sync);
        Click += (_, _) =>
        {
            if (!Enabled) return;
            try { _tap?.Invoke(); }
            catch (Exception exception) { global::Android.Util.Log.Warn("s00pro", $"A settings row action failed. {exception}"); }
        };
        ApplyColors();
    }

    /// <summary>The row of a card or expander on a settings page.</summary>
    public static s00proSettingsRow ForPage(Context context, View source)
    {
        var row = new s00proSettingsRow(context) { _source = source };
        row.Sync();
        return row;
    }

    /// <summary>The row of an item on the detail page (switches, actions, navigation, nested expanders, read-only values).</summary>
    public static s00proSettingsRow ForDetail(Context context, View source)
    {
        var row = new s00proSettingsRow(context) { _source = source, _inDetail = true };
        row.Sync();
        return row;
    }

    /// <summary>A row built by the detail page itself (a stepper, a time, an action) that follows <paramref name="follow"/>.</summary>
    public static s00proSettingsRow Custom(Context context, string title, View? trailing, Action? tap, View? follow = null, Func<string?>? value = null, bool action = false, bool destructive = false)
    {
        var row = new s00proSettingsRow(context) { _inDetail = true };
        row._custom = new CustomRow(title, trailing, tap, follow, value, action, destructive);
        row.Sync();
        return row;
    }

    private sealed record CustomRow(string Title, View? Trailing, Action? Tap, View? Follow, Func<string?>? Value, bool Action, bool Destructive);

    private CustomRow? _custom;

    /// <summary>Hosts a view that is not a row (a preview, a list) with the row insets inside a section card.</summary>
    public static View Embed(Context context, View content, bool padded = true) => new s00proSettingsEmbed(context, content, padded);

    /// <summary>The card or expander this row shows.</summary>
    public View? Source => _source;

    /// <summary>The 18 sp lines of footers (TextAppearance lineHeight needs a MaterialTextView).</summary>
    public static void ApplyFooterLineHeight(TextView view)
    {
        if (view.Context is { } context)
            TextViewCompat.SetLineHeight(view, s00proTokens.Px(context, Resource.Dimension.s00pro_settings_footer_line));
    }

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        ViewTreeObserver?.AddOnPreDrawListener(_preDraw);
        Subscribe(true);
        ApplyColors();
        Sync();
    }

    protected override void OnDetachedFromWindow()
    {
        ViewTreeObserver?.RemoveOnPreDrawListener(_preDraw);
        Subscribe(false);
        base.OnDetachedFromWindow();
    }

    protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
    {
        int width = MeasureSpec.GetSize(widthMeasureSpec);
        if (width > 0 && Context is { } context)
        {
            int max = (int)(width * s00proColors.Fraction(context, Resource.Fraction.s00pro_m3_settings_value_max));
            if (max != _valueMax)
            {
                _valueMax = max;
                _value.SetMaxWidth(max);
            }
        }
        base.OnMeasure(widthMeasureSpec, heightMeasureSpec);
    }

    private void Subscribe(bool on)
    {
        switch (_source)
        {
            case s00proSettingsCard card:
                if (on) card.Changed += SourceChanged; else card.Changed -= SourceChanged;
                break;
            case s00proSettingsExpander expander:
                if (on) expander.Changed += SourceChanged; else expander.Changed -= SourceChanged;
                break;
        }
        foreach (var (view, watcher) in _watched) view.RemoveTextChangedListener(watcher);
        _watched.Clear();
        if (!on) return;
        foreach (var control in ValueControls())
            foreach (var text in TextViews(control))
            {
                var watcher = new TextWatcher(() => Post(Sync));
                text.AddTextChangedListener(watcher);
                _watched.Add((text, watcher));
            }
    }

    private void SourceChanged(object? sender, EventArgs args)
    {
        Sync();
        if (IsAttachedToWindow)
        {
            // The controls may have changed: watch the new ones.
            Subscribe(false);
            Subscribe(true);
        }
    }

    private IEnumerable<View> ValueControls()
    {
        var card = Card;
        if (card is null) yield break;
        if (card.Content is { } content) yield return content;
        if (card.BottomContent is { } bottom) yield return bottom;
        if (_source is s00proSettingsExpander expander)
            foreach (var item in expander.Items)
                if (item is s00proSettingsCard child)
                {
                    if (child.Content is { } c) yield return c;
                    if (child.BottomContent is { } b) yield return b;
                }
    }

    private static IEnumerable<TextView> TextViews(View view)
    {
        switch (view)
        {
            case TextView text:
                yield return text;
                break;
            case ViewGroup group:
                for (int index = 0; index < group.ChildCount && index < 8; index++)
                    if (group.GetChildAt(index) is { } child)
                        foreach (var nested in TextViews(child)) yield return nested;
                break;
        }
    }

    private s00proSettingsCard? Card => _source switch
    {
        s00proSettingsCard card => card,
        s00proSettingsExpander expander => expander.HeaderCard,
        _ => null
    };

    private void ApplyColors()
    {
        var context = this.RequireContext();
        _titleMode = -1;
        _chevron.SetTextColor(s00proTokens.Color(context, Resource.Color.s00pro_settings_chevron));
        var mask = new ColorDrawable(Color.White);
        Foreground = new RippleDrawable(global::Android.Content.Res.ColorStateList.ValueOf(s00proColors.SubtleFill(context)), null, mask);
    }

    /// <summary>Reads the source again: kind, title, value, trailing control, visibility and enabled state.</summary>
    public void Sync()
    {
        if (_syncing) return;
        _syncing = true;
        try
        {
            if (_custom is { } custom) SyncCustom(custom);
            else if (Card is { } card) SyncSource(card);
        }
        catch (Exception exception)
        {
            global::Android.Util.Log.Warn("s00pro", $"A settings row could not read its source. {exception}");
        }
        finally { _syncing = false; }
    }

    private void SyncCustom(CustomRow custom)
    {
        SetTitle(custom.Title, custom.Action, custom.Destructive);
        SetValue(custom.Value?.Invoke());
        Host(_trailing, custom.Trailing);
        SetChevron(false);
        _tap = custom.Tap;
        bool visible = custom.Follow is null || custom.Follow.Visibility == ViewStates.Visible;
        bool enabled = custom.Follow is null || custom.Follow.Enabled;
        if (custom.Trailing is not null && !custom.Trailing.Enabled) enabled = enabled && custom.Action;
        ApplyState(visible, enabled, custom.Tap is not null);
        ContentDescription = Describe(custom.Title, _value.Text);
    }

    private void SyncSource(s00proSettingsCard card)
    {
        bool isExpander = _source is s00proSettingsExpander;
        var kind = isExpander ? s00proSettingsRowKind.Push : s00proSettingsRules.Classify(card);
        bool visible = (_source?.Visibility ?? ViewStates.Visible) == ViewStates.Visible;
        bool enabled = card.Enabled;

        // A list item keeps its picture and supporting text.
        bool entity = card.LeadingView is not null;
        Host(_leading, card.LeadingView);
        var supporting = entity ? card.Description ?? string.Empty : string.Empty;
        // Read-only text too long for the trailing value (an address, a source) goes under the title.
        if (!entity && s00proSettingsRules.Classify(card) == s00proSettingsRowKind.Info
            && s00proSettingsControls.ValueText(card.Content ?? card.BottomContent) is { Length: > LongValue } longText)
            supporting = longText;
        if (_supporting.Text != supporting) _supporting.Text = supporting;
        var supportingVisibility = supporting.Length > 0 ? ViewStates.Visible : ViewStates.Gone;
        if (_supporting.Visibility != supportingVisibility) _supporting.Visibility = supportingVisibility;

        string title = card.Header;
        View? trailing = null;
        string? value = null;
        bool chevron = false;
        Action? tap = null;
        bool action = false, destructive = false;

        switch (kind)
        {
            case s00proSettingsRowKind.Switch:
                trailing = card.Content ?? card.BottomContent;
                var toggle = s00proSettingsControls.ToggleOf(trailing);
                tap = toggle is null ? null : () => { if (toggle.Enabled) toggle.PerformClick(); };
                break;
            case s00proSettingsRowKind.Value:
                value = s00proSettingsRules.ValueOf(card);
                chevron = true;
                tap = () => s00proSettingsNavigation.Open(this, _source);
                break;
            case s00proSettingsRowKind.Push:
                value = isExpander && _source is s00proSettingsExpander expander ? s00proSettingsRules.ValueOf(expander) : s00proSettingsRules.PushValueOf(card);
                chevron = true;
                tap = () => s00proSettingsNavigation.Open(this, _source);
                break;
            case s00proSettingsRowKind.Navigate:
                var contentKind = s00proSettingsControls.KindOf(card.Content);
                // A switch (Signature on, and the page behind it) or a list item's glyph buttons stay on the row.
                if (contentKind is s00proSettingsControlKind.Toggle or s00proSettingsControlKind.IconButtons) trailing = card.Content;
                else if (!entity) value = s00proSettingsControls.FirstText(card.Content);
                else if (card.Content is { } status) trailing = status;
                chevron = card.ActionIcon == s00proIconGlyph.None;
                tap = card.Activate;
                break;
            case s00proSettingsRowKind.Action:
                var button = s00proSettingsControls.ButtonsOf(card.Content ?? card.BottomContent).FirstOrDefault();
                if (string.IsNullOrWhiteSpace(title) && button is not null) title = button.Text ?? string.Empty;
                action = true;
                destructive = card.IsDestructive || (button is not null && s00proSettingsControls.IsDestructive(button));
                if (button is not null) enabled = enabled && button.Enabled;
                tap = button is not null ? () => button.PerformClick() : card.IsClickable ? card.Activate : null;
                break;
            case s00proSettingsRowKind.Info:
                value = s00proSettingsControls.ValueText(card.Content ?? card.BottomContent);
                if (value is { Length: > LongValue }) value = null;
                break;
            default:
                trailing = card.Content ?? card.BottomContent;
                break;
        }

        // Expanders and cards that open something in the detail list show the same chevron.
        if (_inDetail && kind == s00proSettingsRowKind.Push) chevron = true;
        var glyph = card.ActionIcon != s00proIconGlyph.None && kind == s00proSettingsRowKind.Navigate ? card.ActionIcon : s00proIconGlyph.ChevronRight;
        if (_chevron.Icon != glyph) _chevron.Icon = glyph;
        if (card.ActionIcon != s00proIconGlyph.None && kind == s00proSettingsRowKind.Navigate) chevron = true;

        SetTitle(title, action, destructive);
        SetValue(value);
        Host(_trailing, trailing);
        SetChevron(chevron);
        _tap = tap;
        // A row without a title or anything to show (an empty status line) is not drawn.
        if (string.IsNullOrWhiteSpace(title) && trailing is null && value is null && supporting.Length == 0) visible = false;
        ApplyState(visible, enabled, tap is not null);
        var description = card.ContentDescription;
        ContentDescription = string.IsNullOrWhiteSpace(description) ? Describe(title, _value.Text) : description;
    }

    private static string Describe(string title, string? value) => string.IsNullOrWhiteSpace(value) ? title : $"{title}, {value}";

    private void SetChevron(bool shown)
    {
        var visibility = shown ? ViewStates.Visible : ViewStates.Gone;
        if (_chevron.Visibility != visibility) _chevron.Visibility = visibility;
    }

    private void SetTitle(string title, bool action, bool destructive)
    {
        var context = this.RequireContext();
        if (_title.Text != title) _title.Text = title;
        int mode = action ? (destructive ? 2 : 1) : 0;
        if (mode == _titleMode) return;
        _titleMode = mode;
        if (action)
        {
            _title.SetTextColor(destructive ? s00proTokens.Color(context, Resource.Color.s00pro_settings_destructive) : s00proColors.AccentText(context));
            _title.Typeface = Typeface.Create("sans-serif-medium", TypefaceStyle.Normal);
        }
        else
        {
            _title.SetTextColor(s00proColors.PrimaryText(context));
            _title.Typeface = Typeface.Default;
        }
    }

    private void SetValue(string? value)
    {
        if (_value.Text != (value ?? string.Empty)) _value.Text = value ?? string.Empty;
        var visibility = string.IsNullOrWhiteSpace(value) ? ViewStates.Gone : ViewStates.Visible;
        if (_value.Visibility != visibility) _value.Visibility = visibility;
    }

    private void ApplyState(bool visible, bool enabled, bool clickable)
    {
        var visibility = visible ? ViewStates.Visible : ViewStates.Gone;
        if (Visibility != visibility)
        {
            Visibility = visibility;
            (Parent?.Parent as s00proSettingsGroup)?.QueueUpdateEmpty();
        }
        if (base.Enabled != enabled) base.Enabled = enabled;
        float alpha = enabled ? 1f : s00proColors.Fraction(this.RequireContext(), Resource.Fraction.s00pro_m3_settings_disabled_alpha);
        if (Math.Abs(Alpha - alpha) > 0.001f) Alpha = alpha;
        if (Clickable != clickable)
        {
            Clickable = clickable;
            Focusable = clickable;
        }
    }

    /// <summary>Moves <paramref name="view"/> into <paramref name="host"/> (or empties it), keeping a fixed size the view brought.</summary>
    private static void Host(FrameLayout host, View? view)
    {
        var current = host.ChildCount > 0 ? host.GetChildAt(0) : null;
        if (ReferenceEquals(current, view) && view?.Parent == host) return;
        host.RemoveAllViews();
        host.Visibility = view is null ? ViewStates.Gone : ViewStates.Visible;
        if (view is null) return;
        (view.Parent as ViewGroup)?.RemoveView(view);
        int width = view.LayoutParameters?.Width is > 0 and var w ? w : ViewGroup.LayoutParams.WrapContent;
        int height = view.LayoutParameters?.Height is > 0 and var h ? h : ViewGroup.LayoutParams.WrapContent;
        host.AddView(view, new FrameLayout.LayoutParams(width, height, GravityFlags.CenterVertical | GravityFlags.End));
    }

    private sealed class PreDrawListener(Action sync) : Java.Lang.Object, ViewTreeObserver.IOnPreDrawListener
    {
        public bool OnPreDraw()
        {
            sync();
            return true;
        }
    }

    private sealed class TextWatcher(Action changed) : Java.Lang.Object, ITextWatcher
    {
        public void AfterTextChanged(IEditable? s) => changed();
        public void BeforeTextChanged(Java.Lang.ICharSequence? s, int start, int count, int after) { }
        public void OnTextChanged(Java.Lang.ICharSequence? s, int start, int before, int count) { }
    }
}

/// <summary>A view that is not a row, hosted inside a section card with the row insets; it hides with its content.</summary>
internal sealed class s00proSettingsEmbed : FrameLayout
{
    private readonly View? _content;
    private readonly Listener? _listener;

    public s00proSettingsEmbed(Context context, View content, bool padded) : base(context)
    {
        _content = content;
        if (padded) s00proTokens.Pad(this, Resource.Dimension.s00pro_m3_settings_content_padding, Resource.Dimension.s00pro_m3_settings_content_padding_vertical,
            Resource.Dimension.s00pro_m3_settings_content_padding, Resource.Dimension.s00pro_m3_settings_content_padding_vertical);
        (content.Parent as ViewGroup)?.RemoveView(content);
        AddView(content, new LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent));
        _listener = new Listener(Sync);
    }

    private s00proSettingsEmbed(IntPtr handle, JniHandleOwnership transfer) : base(handle, transfer) { }

    protected override void OnAttachedToWindow()
    {
        base.OnAttachedToWindow();
        if (_listener is not null) ViewTreeObserver?.AddOnPreDrawListener(_listener);
        Sync();
    }

    protected override void OnDetachedFromWindow()
    {
        if (_listener is not null) ViewTreeObserver?.RemoveOnPreDrawListener(_listener);
        base.OnDetachedFromWindow();
    }

    private void Sync()
    {
        if (_content is null) return;
        var visibility = _content.Visibility == ViewStates.Visible ? ViewStates.Visible : ViewStates.Gone;
        if (Visibility == visibility) return;
        Visibility = visibility;
        (Parent?.Parent as s00proSettingsGroup)?.QueueUpdateEmpty();
    }

    private sealed class Listener(Action sync) : Java.Lang.Object, ViewTreeObserver.IOnPreDrawListener
    {
        public bool OnPreDraw()
        {
            sync();
            return true;
        }
    }
}
