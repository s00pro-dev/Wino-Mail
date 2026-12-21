using Android.Content;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Personalization;
using s00pro.Core.ViewModels;
using s00pro.Core.ViewModels.Data;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Views.Settings.Personalization;

/// <summary>
/// Personalization (Windows PersonalizationPage, iOS PersonalizationPageViewController): the accent (the Windows palette
/// or the system accent), light, dark or system appearance, the icon style, the s00pro theme gallery entry with the current
/// theme, the wallpaper backdrop switch and the account menu options. Android has no window material, so the Windows
/// backdrop material card is absent.
/// </summary>
/// <remarks>
/// As on iOS and the Mac, the shared ViewModel's navigation work drives the Windows pickers, so the route does not run
/// OnNavigatedTo: this page reads and writes the theme service through <see cref="AndroidAppearanceModel"/> and keeps the
/// ViewModel for preferences and commands.
/// </remarks>
public sealed class PersonalizationPageFragment : SettingsPageFragment<PersonalizationPageViewModel>
{
    protected override void BuildPage()
    {
        var vm = VM;
        var p = vm.PreferencesService;
        if (MainApplication.Services?.GetService<AndroidThemeService>() is not { } themes) return;
        var appearance = Bindings.Own(new AndroidAppearanceModel(themes));

        var swatches = new AccentSwatchRow(Ctx, AppearanceSettingsModel.AccentPalette);
        Bind.Bind(appearance, nameof(AndroidAppearanceModel.AccentHex), s => s.AccentHex, hex => swatches.SelectedHex = hex);
        swatches.Picked += (_, hex) => appearance.AccentHex = hex;
        Bind.Enabled(swatches, appearance, nameof(AndroidAppearanceModel.UseSystemAccent), s => !s.UseSystemAccent);

        // Detail page: the palette (disabled while the system accent is used), then the system accent switch.
        var accent = Expander(Translator.SettingsAccentColor_Title, Translator.SettingsAccentColor_Description, s00proIconGlyph.Color, null,
            swatches,
            Card(Translator.SettingsAccentColor_UseSystemAccentColor, null, s00proIconGlyph.None,
                Bind.Switch(appearance, nameof(AndroidAppearanceModel.UseSystemAccent), s => s.UseSystemAccent, (s, v) => s.UseSystemAccent = v,
                    Translator.SettingsAccentColor_UseSystemAccentColor)));

        var appearanceCard = StackedCard(Translator.SettingsElementTheme_Title, Translator.SettingsElementTheme_SelectThemeDescription, s00proIconGlyph.DarkTheme,
            // Material 3 segmented button with the short Android labels, in the Windows order (system, light, dark).
            Bind.Segmented(appearance, [Translator.Android_Appearance_System, Translator.Android_Appearance_Light, Translator.Android_Appearance_Dark],
                nameof(AndroidAppearanceModel.ThemeIndex), s => s.ThemeIndex, (s, v) => s.ThemeIndex = v));

        var iconStyle = StackedCard(Translator.SettingsIconStyle_Title, Translator.SettingsIconStyle_Description, s00proIconGlyph.IconStyle,
            Bind.Segmented(p, vm.IconStyles.Select(style => style.Title).ToArray(), nameof(p.IconStyle),
                s => vm.IconStyles.FindIndex(style => style.IconStyle == s.IconStyle),
                (s, v) => { if (v >= 0 && v < vm.IconStyles.Count) s.IconStyle = vm.IconStyles[v].IconStyle; }));

        AddGroup(null, accent, appearanceCard, iconStyle);

        // App modes (Windows PersonalizationPage): the modes the bottom bar, rail or switcher card offers; a mode no account provides stays off.
        AddGroup(null, Expander(Translator.SettingsPersonalization_AppModes_Title, Translator.SettingsPersonalization_AppModes_Description, s00proIconGlyph.Grid, null,
            vm.AppModeOptions.Select(AppModeCard).ToArray()));

        // s00pro themes: one entry point into the theme gallery, like the Windows Personalization page.
        var currentName = Caption(string.Empty);
        var currentPreview = new ThemeThumbnailView(Ctx, Resource.Dimension.s00pro_theme_thumb_width, Resource.Dimension.s00pro_theme_thumb_height);
        AddGroup(null, NavigationCard(Translator.ApplicationThemeGallery_Title, Translator.ApplicationThemeGallery_Description, s00proIconGlyph.PaintBrush,
            () => vm.NavigateApplicationThemesCommand.Execute(null), Row(currentName, currentPreview)));
        async void Refresh()
        {
            try
            {
                var all = await themes.GetAvailableThemesAsync();
                var currentId = themes.CurrentApplicationThemeId ?? s00proThemeCatalog.DefaultThemeId;
                var current = all.FirstOrDefault(theme => theme.Id == currentId) ?? all.FirstOrDefault();
                await Dispatcher.ExecuteOnUIThread(() =>
                {
                    if (Bindings.IsDisposed) return;
                    currentName.Text = current?.ThemeName ?? string.Empty;
                    currentPreview.Show(current);
                });
            }
            catch (Exception exception) { ReportError(exception); }
        }
        Refresh();

        var backdrop = Card(Translator.MacOS_Personalization_BackdropTitle, Translator.IOS_Personalization_BackdropDescription, s00proIconGlyph.Image,
            Bind.Switch(appearance, nameof(AndroidAppearanceModel.IsBackdropEnabled), s => s.IsBackdropEnabled, (s, v) => s.IsBackdropEnabled = v,
                Translator.MacOS_Personalization_BackdropTitle));

        AddGroup(null,
            backdrop,
            Card(Translator.SettingsCompactAccountMenuItem_Title, Translator.SettingsCompactAccountMenuItem_Description, s00proIconGlyph.List,
                Bind.Switch(p, nameof(p.IsCompactAccountMenuItemEnabled), s => s.IsCompactAccountMenuItemEnabled, (s, v) => s.IsCompactAccountMenuItemEnabled = v, Translator.SettingsCompactAccountMenuItem_Title)),
            Card(Translator.SettingsAppPreferences_Hides00proAccountButton_Title, Translator.SettingsAppPreferences_Hides00proAccountButton_Description, s00proIconGlyph.Person,
                Bind.Switch(p, nameof(p.Iss00proAccountButtonHidden), s => s.Iss00proAccountButtonHidden, (s, v) => s.Iss00proAccountButtonHidden = v, Translator.SettingsAppPreferences_Hides00proAccountButton_Title)));
    }

    /// <summary>
    /// A wrapping row of round accent swatches (canvas ThemeGallery "Accent"; iOS s00proColorSwatchPicker): 40 dp circles
    /// 12 dp apart, the selected one in a 2 dp on-surface ring.
    /// </summary>
    /// <summary>One app mode row: its switch, and the description and enabled state that follow the accounts.</summary>
    private View AppModeCard(AppModeOptionViewModel option)
    {
        var card = Card(option.Title, option.Description, option.Icon,
            Bind.Switch(option, nameof(option.IsShown), s => s.IsShown, (s, v) => s.IsShown = v, option.Title));
        Bind.Bind(option, nameof(option.Description), s => s.Description, description => card.Description = description);
        Bind.Bind(option, nameof(option.CanToggle), s => s.CanToggle, canToggle => card.IsEnabled = canToggle);
        return card;
    }

    private sealed class AccentSwatchRow : ViewGroup
    {
        private readonly List<(string Hex, View View, GradientDrawable Ring)> _items = [];
        private readonly int _size;
        private readonly int _gap;
        private string? _selected;

        public AccentSwatchRow(Context context, IReadOnlyList<string> colors) : base(context)
        {
            _size = s00proTokens.Px(context, Resource.Dimension.s00pro_m3_swatch);
            _gap = s00proTokens.Px(context, Resource.Dimension.s00pro_m3_swatch_gap);
            foreach (var hex in colors)
            {
                var fill = new GradientDrawable();
                fill.SetShape(ShapeType.Oval);
                fill.SetColor(s00proColors.FromHexString(hex) ?? s00proTokens.Color(context, Resource.Color.s00pro_swatch_fallback));
                var ring = new GradientDrawable();
                ring.SetShape(ShapeType.Oval);
                ring.SetColor(Color.Transparent);
                var swatch = new View(context) { Background = fill, Foreground = ring, Clickable = true, Focusable = true };
                swatch.ContentDescription = string.Format(System.Globalization.CultureInfo.CurrentCulture, Translator.Accessibility_ColorOption, hex);
                swatch.Click += (_, _) =>
                {
                    if (!Enabled) return;
                    SelectedHex = hex;
                    Picked?.Invoke(this, hex);
                };
                AddView(swatch, new LayoutParams(_size, _size));
                _items.Add((hex, swatch, ring));
            }
        }

        public event EventHandler<string>? Picked;

        private int Columns(int width) => Math.Max(1, (width + _gap) / (_size + _gap));

        protected override void OnMeasure(int widthMeasureSpec, int heightMeasureSpec)
        {
            int width = MeasureSpec.GetSize(widthMeasureSpec);
            var cell = MeasureSpec.MakeMeasureSpec(_size, MeasureSpecMode.Exactly);
            for (int index = 0; index < ChildCount; index++) GetChildAt(index)?.Measure(cell, cell);
            int rows = (ChildCount + Columns(width) - 1) / Columns(width);
            SetMeasuredDimension(width, rows == 0 ? 0 : rows * _size + (rows - 1) * _gap);
        }

        protected override void OnLayout(bool changed, int l, int t, int r, int b)
        {
            int columns = Columns(r - l);
            bool rtl = LayoutDirection == global::Android.Views.LayoutDirection.Rtl;
            for (int index = 0; index < ChildCount; index++)
            {
                int x = (index % columns) * (_size + _gap);
                int y = (index / columns) * (_size + _gap);
                if (rtl) x = r - l - x - _size;
                GetChildAt(index)?.Layout(x, y, x + _size, y + _size);
            }
        }

        public string? SelectedHex
        {
            get => _selected;
            set
            {
                _selected = value;
                var context = this.RequireContext();
                foreach (var (hex, view, ring) in _items)
                {
                    bool selected = string.Equals(hex, value, StringComparison.OrdinalIgnoreCase);
                    ring.SetStroke(selected ? s00proTokens.Px(context, Resource.Dimension.s00pro_m3_swatch_ring) : 0, s00proColors.PrimaryText(context));
                    view.Selected = selected;
                }
            }
        }

        public override bool Enabled
        {
            get => base.Enabled;
            set
            {
                base.Enabled = value;
                Alpha = value ? 1f : s00proColors.Fraction(this.RequireContext(), Resource.Fraction.s00pro_m3_disabled_alpha);
            }
        }
    }
}
