using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Controls;

/// <summary>
/// Icon from the s00proIcons fonts. FontFamily comes from the implicit style in Styles/s00proIcons.xaml,
/// which follows the element theme and the user's icon style, so it is never set here.
/// FontSize is left to FontIcon's default and to the hosting control (AppBarButton, NavigationViewItem...).
/// </summary>
public partial class s00proFontIcon : FontIcon
{
    [GeneratedDependencyProperty(DefaultValue = s00proIconGlyph.None)]
    public partial s00proIconGlyph Icon { get; set; }

    partial void OnIconChanged(s00proIconGlyph newValue) => Glyph = s00proIconGlyphs.GetGlyph(newValue);
}
