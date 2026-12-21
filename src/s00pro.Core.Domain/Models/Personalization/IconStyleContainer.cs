using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Personalization;

public class IconStyleContainer
{
    public IconStyleContainer(s00proIconStyle iconStyle, string title)
    {
        IconStyle = iconStyle;
        Title = title;
    }

    public s00proIconStyle IconStyle { get; }
    public string Title { get; }
}
