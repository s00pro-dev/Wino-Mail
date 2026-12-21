using Android.Content;
using Android.Graphics;
using Android.Widget;
using AndroidX.Core.Widget;

namespace s00pro.Presentation.Android;

/// <summary>Text appearances of code-built views (Resources/values/s00pro_text.xml).</summary>
public enum s00proTextStyle
{
    Tiny,
    Caption,
    CaptionStrong,
    Description,
    Body,
    BodySecondary,
    BodyStrong,
    BodyLarge,
    BodyLargeStrong,
    Subtitle,
    Title,
    Display,
    TopAppBarTitle,
    Subheader,
    ItemTitle,
    ItemSupporting,
    Label,
    SettingsRowTitle,
    SettingsRowValue,
    SettingsSectionHeader,
    SettingsFooter
}

/// <summary>
/// The design tokens for views built in code (Settings pages, form dialogs): sizes from Resources/values/s00pro_scale.xml,
/// colours from the s00pro_* colour resources (light and night) and text appearances from s00pro_text.xml. Code passes
/// resource ids, never literal sizes or colours, so a restyle changes resources only.
/// </summary>
public static class s00proTokens
{
    /// <summary>A dimension token in pixels.</summary>
    public static int Px(Context context, int dimenResource)
        => context.Resources?.GetDimensionPixelSize(dimenResource) ?? 0;

    /// <summary>A dimension token in pixels as a float (radii, strokes).</summary>
    public static float PxF(Context context, int dimenResource)
        => context.Resources?.GetDimension(dimenResource) ?? 0f;

    /// <summary>A dimension token in dp (APIs that take dp, such as s00proIcons glyph sizes).</summary>
    public static double Dp(Context context, int dimenResource)
        => PxF(context, dimenResource) / s00proUnits.Density(context);

    /// <summary>A colour token for the context's appearance.</summary>
    public static Color Color(Context context, int colorResource) => s00proColors.FromResource(context, colorResource);

    /// <summary>The style resource of a text appearance.</summary>
    public static int StyleResource(s00proTextStyle style) => style switch
    {
        s00proTextStyle.Tiny => Resource.Style.TextAppearance_s00proKit_Tiny,
        s00proTextStyle.Caption => Resource.Style.TextAppearance_s00proKit_Caption,
        s00proTextStyle.CaptionStrong => Resource.Style.TextAppearance_s00proKit_CaptionStrong,
        s00proTextStyle.Description => Resource.Style.TextAppearance_s00proKit_Description,
        s00proTextStyle.BodySecondary => Resource.Style.TextAppearance_s00proKit_BodySecondary,
        s00proTextStyle.BodyStrong => Resource.Style.TextAppearance_s00proKit_BodyStrong,
        s00proTextStyle.BodyLarge => Resource.Style.TextAppearance_s00proKit_BodyLarge,
        s00proTextStyle.BodyLargeStrong => Resource.Style.TextAppearance_s00proKit_BodyLargeStrong,
        s00proTextStyle.Subtitle => Resource.Style.TextAppearance_s00proKit_Subtitle,
        s00proTextStyle.Title => Resource.Style.TextAppearance_s00proKit_Title,
        s00proTextStyle.Display => Resource.Style.TextAppearance_s00proKit_Display,
        s00proTextStyle.TopAppBarTitle => Resource.Style.TextAppearance_s00proKit_TopAppBarTitle,
        s00proTextStyle.Subheader => Resource.Style.TextAppearance_s00proKit_Subheader,
        s00proTextStyle.ItemTitle => Resource.Style.TextAppearance_s00proKit_ItemTitle,
        s00proTextStyle.ItemSupporting => Resource.Style.TextAppearance_s00proKit_ItemSupporting,
        s00proTextStyle.Label => Resource.Style.TextAppearance_s00proKit_Label,
        s00proTextStyle.SettingsRowTitle => Resource.Style.TextAppearance_s00proKit_SettingsRowTitle,
        s00proTextStyle.SettingsRowValue => Resource.Style.TextAppearance_s00proKit_SettingsRowValue,
        s00proTextStyle.SettingsSectionHeader => Resource.Style.TextAppearance_s00proKit_SettingsSectionHeader,
        s00proTextStyle.SettingsFooter => Resource.Style.TextAppearance_s00proKit_SettingsFooter,
        _ => Resource.Style.TextAppearance_s00proKit_Body
    };

    /// <summary>Applies a text appearance (size, weight, colour) to <paramref name="view"/>.</summary>
    public static T Style<T>(T view, s00proTextStyle style) where T : TextView
    {
        TextViewCompat.SetTextAppearance(view, StyleResource(style));
        return view;
    }

    /// <summary>Padding from dimension tokens (start, top, end, bottom; 0 for none).</summary>
    public static void Pad(global::Android.Views.View view, int start, int top, int end, int bottom)
    {
        var context = view.Context ?? throw new InvalidOperationException("The view has no context.");
        int Read(int resource) => resource == 0 ? 0 : Px(context, resource);
        view.SetPaddingRelative(Read(start), Read(top), Read(end), Read(bottom));
    }
}
