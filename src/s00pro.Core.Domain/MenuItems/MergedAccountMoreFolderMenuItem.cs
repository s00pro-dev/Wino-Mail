using System;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Core.Domain.MenuItems;

public class MergedAccountMoreFolderMenuItem : MenuItemBase<object, IMenuItem>
{
    public MergedAccountMoreFolderMenuItem(object parameter, Guid? entityId, IMenuItem parentMenuItem = null) : base(parameter, entityId, parentMenuItem)
    {
    }
}
