using Android.Content;
using Android.Content.Res;
using Android.Graphics;
using Android.Widget;
using Google.Android.Material.Button;
using Google.Android.Material.MaterialSwitch;
using Google.Android.Material.Slider;
using Google.Android.Material.TextField;

namespace s00pro.Presentation.Android;

/// <summary>
/// Paints Material Components in the selected theme's accent. The app theme's colorPrimary is the static s00pro accent
/// resource (no Material dynamic colour), so controls created while a theme with another accent is active take
/// <see cref="s00proColors.Accent"/> through their tint lists. Activities are recreated when the accent changes, so a
/// control is tinted once when it is created.
/// </summary>
public static class s00proMaterialAccent
{
    private static readonly int[] Checked = [global::Android.Resource.Attribute.StateChecked];
    private static readonly int[] Disabled = [-global::Android.Resource.Attribute.StateEnabled];
    private static readonly int[] Focused = [global::Android.Resource.Attribute.StateFocused];
    private static readonly int[] Any = [];

    /// <summary>True when a theme accent differs from the resource accent.</summary>
    public static bool IsActive => s00proColors.AccentOverride is not null;

    public static MaterialSwitch Tint(MaterialSwitch control)
    {
        if (!IsActive || control.Context is not { } context) return control;
        var accent = s00proColors.Accent(context);
        control.TrackTintList = new ColorStateList([Checked, Any], [accent, s00proColors.FromResource(context, Resource.Color.s00pro_surface_variant)]);
        control.ThumbTintList = new ColorStateList([Checked, Any], [s00proColors.OnAccent(context), s00proColors.SecondaryText(context)]);
        return control;
    }

    public static MaterialButton Tint(MaterialButton button, bool filled)
    {
        if (!IsActive || button.Context is not { } context) return button;
        if (filled)
        {
            button.BackgroundTintList = ColorStateList.ValueOf(s00proColors.Accent(context));
            button.SetTextColor(s00proColors.OnAccent(context));
            button.IconTint = ColorStateList.ValueOf(s00proColors.OnAccent(context));
        }
        else
        {
            button.SetTextColor(s00proColors.AccentText(context));
        }
        return button;
    }

    public static CompoundButton Tint(CompoundButton button)
    {
        if (!IsActive || button.Context is not { } context) return button;
        button.ButtonTintList = new ColorStateList([Checked, Any], [s00proColors.Accent(context), s00proColors.SecondaryText(context)]);
        return button;
    }

    public static Slider Tint(Slider slider)
    {
        if (!IsActive || slider.Context is not { } context) return slider;
        var accent = ColorStateList.ValueOf(s00proColors.Accent(context));
        slider.TrackActiveTintList = accent;
        slider.ThumbTintList = accent;
        slider.HaloTintList = ColorStateList.ValueOf(s00proColors.WithAlpha(s00proColors.Accent(context), 0.2));
        return slider;
    }

    public static TextInputLayout Tint(TextInputLayout layout)
    {
        if (!IsActive || layout.Context is not { } context) return layout;
        var accent = s00proColors.Accent(context);
        layout.SetBoxStrokeColorStateList(new ColorStateList([Focused, Disabled, Any], [accent, s00proColors.Outline(context), s00proColors.Outline(context)]));
        layout.HintTextColor = ColorStateList.ValueOf(accent);
        return layout;
    }

    /// <summary>A checked toggle-group button: the accent wash behind accent text (canvas Components, segmented control).</summary>
    public static MaterialButton TintSegment(MaterialButton button)
    {
        if (button.Context is not { } context) return button;
        var accent = s00proColors.Accent(context);
        button.BackgroundTintList = new ColorStateList([Checked, Any], [s00proColors.WithAlpha(accent, 0.16), Color.Transparent]);
        button.SetTextColor(new ColorStateList([Checked, Any], [s00proColors.AccentText(context), s00proColors.PrimaryText(context)]));
        button.StrokeColor = ColorStateList.ValueOf(s00proColors.Outline(context));
        return button;
    }

    /// <summary>
    /// The mail list's Material 3 segmented button (canvas Material pass, Focused / Other): the secondary container
    /// behind the checked segment with its check icon, outline strokes, on-surface text.
    /// </summary>
    public static MaterialButton TintM3Segment(MaterialButton button)
    {
        if (button.Context is not { } context) return button;
        button.BackgroundTintList = new ColorStateList([Checked, Any], [s00proColors.SecondaryContainer(context), Color.Transparent]);
        var text = new ColorStateList([Checked, Any], [s00proColors.PrimaryText(context), s00proColors.SecondaryText(context)]);
        button.SetTextColor(text);
        button.IconTint = text;
        button.StrokeColor = ColorStateList.ValueOf(s00proColors.Outline(context));
        return button;
    }

    /// <summary>The navigation bar and rail: the pill indicator in the secondary container.</summary>
    public static Google.Android.Material.Navigation.NavigationBarView Tint(Google.Android.Material.Navigation.NavigationBarView bar)
    {
        if (bar.Context is not { } context) return bar;
        bar.ItemActiveIndicatorColor = ColorStateList.ValueOf(s00proColors.SecondaryContainer(context));
        var selected = new ColorStateList([Checked, Any], [s00proColors.PrimaryText(context), s00proColors.SecondaryText(context)]);
        bar.ItemIconTintList = selected;
        bar.ItemTextColor = selected;
        return bar;
    }

    /// <summary>The tonal FAB (primary container, 16 dp corners from the theme style).</summary>
    public static Google.Android.Material.FloatingActionButton.FloatingActionButton Tint(Google.Android.Material.FloatingActionButton.FloatingActionButton fab)
    {
        if (fab.Context is not { } context) return fab;
        fab.BackgroundTintList = ColorStateList.ValueOf(s00proColors.PrimaryContainer(context));
        fab.ImageTintList = ColorStateList.ValueOf(s00proColors.OnPrimaryContainer(context));
        return fab;
    }

    /// <summary>The fragment manager of the activity that hosts <paramref name="context"/> (for Material pickers).</summary>
    public static AndroidX.Fragment.App.FragmentManager? FragmentManager(Context? context)
    {
        while (context is not null)
        {
            if (context is AndroidX.Fragment.App.FragmentActivity activity) return activity.SupportFragmentManager;
            context = (context as ContextWrapper)?.BaseContext;
        }
        return null;
    }
}
