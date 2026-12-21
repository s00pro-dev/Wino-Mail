using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.MenuItems;

/// <summary>
/// A collapsible mode group in the settings pane. Groups are pane affordances only: they are not
/// navigation targets, so invoking one expands it rather than navigating.
/// </summary>
public partial class SettingsShellGroupMenuItem(string title, s00proIconGlyph icon)
    : MenuItemBase<string, SettingsShellPageMenuItem>(title, entityId: null)
{
    [ObservableProperty]
    public partial string Title { get; set; } = title;

    public s00proIconGlyph Icon { get; } = icon;
}
