using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Calendar;

public sealed record CalendarContextMenuAction(
    CalendarContextMenuActionType ActionType,
    CalendarEventTargetType? TargetType = null,
    CalendarItemShowAs? ShowAs = null,
    CalendarItemStatus? ResponseStatus = null);
