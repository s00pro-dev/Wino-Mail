using Android.Graphics;
using Android.Widget;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Translations;
using s00pro.Mail.ViewModels;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Views.Settings.GeneralAndMail;

/// <summary>
/// Read and compose pane: reader and composer fonts, spell check and rendering options (Windows ReadComposePanePage,
/// iOS ReadComposePanePageViewController). A phone has no reading pane to lay out and no detached compose window, so
/// only the font, spell check and rendering options apply, as on iOS.
/// </summary>
public sealed class ReadComposePanePageFragment : SettingsPageFragment<ReadComposePanePageViewModel>
{
    // English literal used only for the font preview sample (Windows shows a fixed sample too).
    private const string PreviewSample = "The quick brown fox jumps over the lazy dog.";

    /// <summary>The Android system font families, used when the shared font list is unavailable.</summary>
    private static readonly List<string> SystemFamilies =
        ["sans-serif", "sans-serif-condensed", "sans-serif-light", "sans-serif-medium", "serif", "monospace", "serif-monospace", "casual", "cursive"];

    protected override void BuildPage()
    {
        var vm = VM;
        var p = vm.PreferencesService;
        var fonts = AvailableFonts();

        var readerPreview = Text(PreviewSample, s00proTextStyle.Body);
        void UpdateReader() => ApplyPreviewFont(readerPreview, vm.CurrentReaderFont, vm.CurrentReaderFontSize);
        Bind.Bind(vm, nameof(vm.CurrentReaderFont), s => s.CurrentReaderFont, _ => UpdateReader());
        Bind.Bind(vm, nameof(vm.CurrentReaderFontSize), s => s.CurrentReaderFontSize, _ => UpdateReader());

        var composerPreview = Text(PreviewSample, s00proTextStyle.Body);
        void UpdateComposer() => ApplyPreviewFont(composerPreview, vm.CurrentComposerFont, vm.CurrentComposerFontSize);
        Bind.Bind(vm, nameof(vm.CurrentComposerFont), s => s.CurrentComposerFont, _ => UpdateComposer());
        Bind.Bind(vm, nameof(vm.CurrentComposerFontSize), s => s.CurrentComposerFontSize, _ => UpdateComposer());

        AddGroup(null,
            Expander(Translator.SettingsReaderFont_Title, Translator.SettingsReaderFontFamily_Description, s00proIconGlyph.TextFont, null,
                StackedCard(Translator.SettingsFontFamily_Title, null, s00proIconGlyph.None,
                    Bind.PopUp<ReadComposePanePageViewModel, string>(vm, _ => fonts, font => font,
                        nameof(vm.CurrentReaderFont), s => s.CurrentReaderFont, (s, v) => s.CurrentReaderFont = v)),
                StackedCard(Translator.SettingsFontSize_Title, null, s00proIconGlyph.None,
                    Bind.Stepper(vm, nameof(vm.CurrentReaderFontSize), s => s.CurrentReaderFontSize, (s, v) => s.CurrentReaderFontSize = v, 8, 48,
                        accessibilityLabel: Translator.SettingsFontSize_Title)),
                StackedCard(Translator.SettingsFontPreview_Title, null, s00proIconGlyph.None, readerPreview)),
            Expander(Translator.SettingsComposerFont_Title, Translator.SettingsComposerFontFamily_Description, s00proIconGlyph.TextFont, null,
                StackedCard(Translator.SettingsFontFamily_Title, null, s00proIconGlyph.None,
                    Bind.PopUp<ReadComposePanePageViewModel, string>(vm, _ => fonts, font => font,
                        nameof(vm.CurrentComposerFont), s => s.CurrentComposerFont, (s, v) => s.CurrentComposerFont = v)),
                StackedCard(Translator.SettingsFontSize_Title, null, s00proIconGlyph.None,
                    Bind.Stepper(vm, nameof(vm.CurrentComposerFontSize), s => s.CurrentComposerFontSize, (s, v) => s.CurrentComposerFontSize = v, 8, 48,
                        accessibilityLabel: Translator.SettingsFontSize_Title)),
                StackedCard(Translator.SettingsFontPreview_Title, null, s00proIconGlyph.None, composerPreview)),
            Expander(Translator.SettingsComposerSpellCheck_Title, Translator.SettingsComposerSpellCheck_Description, s00proIconGlyph.TextProofingTools, null,
                Card(Translator.SettingsComposerSpellCheckEnabled_Title, null, s00proIconGlyph.None,
                    Bind.Switch(p, nameof(p.IsComposerSpellCheckEnabled), s => s.IsComposerSpellCheckEnabled, (s, v) => s.IsComposerSpellCheckEnabled = v, Translator.SettingsComposerSpellCheckEnabled_Title)),
                Card(Translator.SettingsComposerAutoCorrect_Title, Translator.SettingsComposerAutoCorrect_Description, s00proIconGlyph.None,
                    Bind.Switch(p, nameof(p.IsComposerAutoCorrectEnabled), s => s.IsComposerAutoCorrectEnabled, (s, v) => s.IsComposerAutoCorrectEnabled = v, Translator.SettingsComposerAutoCorrect_Title)),
                StackedCard(Translator.SettingsComposerSpellCheckLanguage_Title, null, s00proIconGlyph.None,
                    Bind.PopUp<ReadComposePanePageViewModel, AppLanguageModel>(vm, s => s.AvailableSpellCheckLanguages, language => language.DisplayName,
                        nameof(vm.CurrentSpellCheckLanguage), s => s.CurrentSpellCheckLanguage, (s, v) => s.CurrentSpellCheckLanguage = v))));

        AddGroup(null,
            NavigationCard(Translator.ReaderActions_Title, Translator.ReaderActions_EntryDescription, s00proIconGlyph.ReOrderDotsVertical,
                () => vm.OpenReaderActionsCommand.Execute(null)),
            Card(Translator.SettingsLoadStyles_Title, null, s00proIconGlyph.Color,
                Bind.Switch(p, nameof(p.RenderStyles), s => s.RenderStyles, (s, v) => s.RenderStyles = v, Translator.SettingsLoadStyles_Title)),
            Card(Translator.SettingsLoadPlaintextLinks_Title, null, s00proIconGlyph.Link,
                Bind.Switch(p, nameof(p.RenderPlaintextLinks), s => s.RenderPlaintextLinks, (s, v) => s.RenderPlaintextLinks = v, Translator.SettingsLoadPlaintextLinks_Title)));
    }

    /// <summary>The shared font list; the Android system families when it is unavailable (as iOS falls back to UIFont).</summary>
    private List<string> AvailableFonts()
    {
        try
        {
            var fonts = VM.AvailableFonts;
            if (fonts is { Count: > 0 }) return fonts;
        }
        catch (Exception exception) { ReportError(exception); }
        return SystemFamilies;
    }

    private static void ApplyPreviewFont(TextView label, string? family, int size)
    {
        var points = Math.Clamp(size <= 0 ? 13 : size, 8, 48);
        label.SetTextSize(global::Android.Util.ComplexUnitType.Sp, points);
        label.Typeface = string.IsNullOrWhiteSpace(family) ? Typeface.Default : Typeface.Create(family, TypefaceStyle.Normal);
    }
}
