using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Calendar;

public record CalendarItemTarget(CalendarItem Item, CalendarEventTargetType TargetType);
