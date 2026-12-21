using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Text.Style;
using Android.Views;
using Android.Widget;
using Google.Android.Material.Button;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Controls.Android.Settings;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Views.Dialogs;

/// <summary>
/// A small rich text editor for signatures and email templates (iOS s00proRichTextEditorView, which uses the WebKit mail
/// editor): a formatting row (bold, italic, underline, clear formatting) over a multi-line field. The text is HTML in and
/// out through the platform's HTML conversion, which keeps paragraphs, line breaks, bold, italic, underline, links and
/// colours. The WebView mail editor session (compose) can replace it once it exists for Android.
/// </summary>
public sealed class s00proHtmlTextEditor : LinearLayout
{
    private readonly EditText _field;

    /// <param name="minimumHeight">The minimum height dimension token of the field (0: s00pro_editor_min_height).</param>
    public s00proHtmlTextEditor(Context context, string accessibilityLabel, int minimumHeight = 0) : base(context)
    {
        Orientation = Orientation.Vertical;
        var tools = new LinearLayout(context) { Orientation = Orientation.Horizontal };
        tools.AddView(Tool(context, s00proIconGlyph.TextBold, Translator.Composer_Bold, () => ToggleStyle(TypefaceStyle.Bold)));
        tools.AddView(Tool(context, s00proIconGlyph.TextItalic, Translator.Composer_Italic, () => ToggleStyle(TypefaceStyle.Italic)));
        tools.AddView(Tool(context, s00proIconGlyph.TextUnderline, Translator.Composer_Underline, ToggleUnderline));
        tools.AddView(Tool(context, s00proIconGlyph.TextClearFormatting, Translator.Composer_ClearFormatting, ClearFormatting));
        AddView(tools);

        _field = new EditText(context)
        {
            InputType = InputTypes.ClassText | InputTypes.TextFlagMultiLine | InputTypes.TextFlagCapSentences,
            Gravity = GravityFlags.Top | GravityFlags.Start,
            ContentDescription = accessibilityLabel
        };
        _field.SetMinHeight(s00proTokens.Px(context, minimumHeight == 0 ? Resource.Dimension.s00pro_editor_min_height : minimumHeight));
        _field.SetTextColor(s00proColors.PrimaryText(context));
        _field.SetBackgroundResource(Resource.Drawable.s00pro_editor_background);
        int pad = s00proTokens.Px(context, Resource.Dimension.s00pro_space_m);
        _field.SetPadding(pad, pad, pad, pad);
        _field.TextChanged += (_, _) => ContentChanged?.Invoke(this, EventArgs.Empty);
        AddView(_field, new LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent) { TopMargin = s00proTokens.Px(context, Resource.Dimension.s00pro_space_2xs) });
    }

    /// <summary>Raised on every edit.</summary>
    public event EventHandler? ContentChanged;

    public EditText Field => _field;

    /// <summary>The content as HTML (a paragraph per line block).</summary>
    public string Html
    {
        get
        {
            if (_field.EditableText is not { } text || text.Length() == 0) return string.Empty;
            return (OperatingSystem.IsAndroidVersionAtLeast(24)
                ? global::Android.Text.Html.ToHtml(text, ToHtmlOptions.ParagraphLinesIndividual)
                : global::Android.Text.Html.ToHtml(text)) ?? string.Empty;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) { _field.Text = string.Empty; return; }
            var spanned = OperatingSystem.IsAndroidVersionAtLeast(24)
                ? global::Android.Text.Html.FromHtml(value, FromHtmlOptions.ModeCompact)
                : global::Android.Text.Html.FromHtml(value);
            _field.SetText(spanned, TextView.BufferType.Spannable);
        }
    }

    private static MaterialButton Tool(Context context, s00proIconGlyph glyph, string label, Action action)
    {
        var button = new MaterialButton(context, null, Resource.Attribute.materialIconButtonStyle)
        {
            Icon = s00proIcons.Drawable(context, glyph, s00proTokens.Dp(context, Resource.Dimension.s00pro_glyph_ml), s00proColors.PrimaryText(context)),
            ContentDescription = label
        };
        button.IconTint = global::Android.Content.Res.ColorStateList.ValueOf(s00proColors.PrimaryText(context));
        if (OperatingSystem.IsAndroidVersionAtLeast(26)) button.TooltipText = label;
        button.Click += (_, _) => action();
        return button;
    }

    private (int Start, int End) Selection()
    {
        int start = Math.Max(0, Math.Min(_field.SelectionStart, _field.SelectionEnd));
        int end = Math.Max(0, Math.Max(_field.SelectionStart, _field.SelectionEnd));
        return (start, end);
    }

    private void ToggleStyle(TypefaceStyle style)
    {
        var (start, end) = Selection();
        if (start == end || _field.EditableText is not { } text) return;
        var existing = text.GetSpans(start, end, Java.Lang.Class.FromType(typeof(StyleSpan)))?.OfType<StyleSpan>().Where(span => span.Style == style).ToList() ?? [];
        if (existing.Count > 0) foreach (var span in existing) text.RemoveSpan(span);
        else text.SetSpan(new StyleSpan(style), start, end, SpanTypes.ExclusiveExclusive);
        ContentChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ToggleUnderline()
    {
        var (start, end) = Selection();
        if (start == end || _field.EditableText is not { } text) return;
        var existing = text.GetSpans(start, end, Java.Lang.Class.FromType(typeof(UnderlineSpan)))?.OfType<UnderlineSpan>().ToList() ?? [];
        if (existing.Count > 0) foreach (var span in existing) text.RemoveSpan(span);
        else text.SetSpan(new UnderlineSpan(), start, end, SpanTypes.ExclusiveExclusive);
        ContentChanged?.Invoke(this, EventArgs.Empty);
    }

    private void ClearFormatting()
    {
        var (start, end) = Selection();
        if (_field.EditableText is not { } text) return;
        if (start == end) { start = 0; end = text.Length(); }
        var spans = text.GetSpans(start, end, Java.Lang.Class.FromType(typeof(CharacterStyle)))?.OfType<CharacterStyle>().ToList() ?? [];
        foreach (var span in spans) text.RemoveSpan(span);
        ContentChanged?.Invoke(this, EventArgs.Empty);
    }
}
