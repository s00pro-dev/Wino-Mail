#nullable enable

using s00pro.Core.Domain.Entities.Calendar;

namespace s00pro.Core.Domain.Models.Calendar;

public sealed record AccountCalendarPickingResult(AccountCalendar? PickedCalendar, bool ShouldNavigateToCalendarSettings);
