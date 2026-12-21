#nullable enable
using System;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Calendar;

namespace s00pro.Core.Domain.Interfaces;

/// <summary>
/// Answers what an account's calendars, or one calendar, can do. Never returns null; an unknown
/// account or calendar yields <see cref="CalendarCapabilities.None"/>.
/// </summary>
public interface ICalendarCapabilityService
{
    Task<CalendarCapabilities> GetAccountCapabilitiesAsync(Guid accountId);

    Task<CalendarCapabilities> GetCalendarCapabilitiesAsync(Guid calendarId);
}
