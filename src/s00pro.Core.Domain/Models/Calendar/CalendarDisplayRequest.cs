using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Calendar;

public readonly record struct CalendarDisplayRequest(CalendarDisplayType DisplayType, DateOnly AnchorDate);
