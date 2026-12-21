using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Controls;

/// <summary>
/// IconSource counterpart of <see cref="s00proFontIcon"/>. The FontIcon it creates is not a s00proFontIcon,
/// so the implicit style does not reach it; it always uses the monochrome font.
/// </summary>
public partial class s00proFontIconSource : FontIconSource
{
    private static readonly FontFamily MonochromeFontFamily = new("ms-appx:///Assets/WinoIcons.ttf#WinoIcons");

    [GeneratedDependencyProperty(DefaultValue = s00proIconGlyph.None)]
    public partial s00proIconGlyph Icon { get; set; }

    public s00proFontIconSource()
    {
        FontFamily = MonochromeFontFamily;
    }

    partial void OnIconChanged(s00proIconGlyph newValue) => Glyph = s00proIconGlyphs.GetGlyph(newValue);
}
