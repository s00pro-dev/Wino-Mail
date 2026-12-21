using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Personalization;

public class ElementThemeContainer
{
    public ElementThemeContainer(ApplicationElementTheme nativeTheme, string title)
    {
        NativeTheme = nativeTheme;
        Title = title;
    }

    public ApplicationElementTheme NativeTheme { get; set; }
    public string Title { get; set; }
}
