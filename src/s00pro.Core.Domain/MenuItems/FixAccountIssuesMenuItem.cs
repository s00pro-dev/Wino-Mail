using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Folders;

namespace s00pro.Core.Domain.MenuItems;

public class FixAccountIssuesMenuItem : MenuItemBase<IMailItemFolder, FolderMenuItem>
{
    public MailAccount Account { get; }

    public FixAccountIssuesMenuItem(MailAccount account, IMenuItem parentAccountMenuItem) : base(null, null, parentAccountMenuItem)
    {
        Account = account;
    }
}
