using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Models.Calendar;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Core.Domain.Models.Menus;

namespace s00pro.Core.Domain.Interfaces;

public interface IContextMenuItemService
{
    IEnumerable<FolderOperationMenuItem> GetFolderContextMenuActions(IBaseFolderMenuItem folderInformation);
    IEnumerable<MailOperationMenuItem> GetMailItemContextMenuActions(IEnumerable<MailCopy> selectedMailItems);
    IEnumerable<MailOperationMenuItem> GetMailItemRenderMenuActions(MailCopy mailItem, bool isDarkEditor);
    IReadOnlyList<CalendarContextMenuItem> GetCalendarItemContextMenuItems(CalendarItem calendarItem);
}
