using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace s00pro.Mail.Controls.AccountIcon;

/// <summary>
/// Font icon backed by s00pro's packaged icon font.
/// </summary>
public partial class s00proFontIcon : FontIcon
{
    internal const string FontFamilyUri = "ms-appx:///s00pro.Mail.Controls.WinUI/Assets/WinoIcons.ttf#WinoIcons";

    public s00proFontIcon()
    {
        FontFamily = new FontFamily(FontFamilyUri);
    }
}

/// <summary>
/// Shareable icon source backed by s00pro's packaged icon font.
/// </summary>
public partial class s00proFontIconSource : FontIconSource
{
    public s00proFontIconSource()
    {
        FontFamily = new FontFamily(s00proFontIcon.FontFamilyUri);
    }

    protected override IconElement CreateIconElementCore() => new s00proFontIcon();
}
