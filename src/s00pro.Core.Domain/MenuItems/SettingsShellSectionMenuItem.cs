using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.MenuItems;

public partial class SettingsShellSectionMenuItem(string title, s00proIconGlyph icon) : MenuItemBase
{
    [ObservableProperty]
    public partial string Title { get; set; } = title;

    public s00proIconGlyph Icon { get; } = icon;
}
