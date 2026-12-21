using s00pro.Calendar.ViewModels.Data;
using s00pro.Core.Domain.Models.Calendar;

namespace s00pro.Calendar.ViewModels.Messages;

public sealed record CalendarItemContextActionRequestedMessage(
    CalendarItemViewModel CalendarItemViewModel,
    CalendarContextMenuAction Action);
