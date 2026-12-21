using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Core.Domain.MenuItems;

/// <summary>
/// A settings section in the pane. Entries inside a collapsible group carry that group as
/// their <see cref="IMenuItem.ParentMenuItem"/> so a shell can expand and realize the group
/// before it selects the entry.
/// </summary>
public partial class SettingsShellPageMenuItem(
    s00proPage pageType,
    string title,
    string description,
    s00proIconGlyph icon,
    IMenuItem parentMenuItem = null) : MenuItemBase(entityId: null, parentMenuItem)
{
    public s00proPage PageType { get; } = pageType;

    [ObservableProperty]
    public partial string Title { get; set; } = title;

    [ObservableProperty]
    public partial string Description { get; set; } = description;

    // s00proIconGlyph is source-generated in this assembly, so [ObservableProperty] cannot resolve it.
    public s00proIconGlyph Icon { get; } = icon;
}
