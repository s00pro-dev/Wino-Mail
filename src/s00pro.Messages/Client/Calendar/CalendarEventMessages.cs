using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Calendar;

namespace s00pro.Messaging.Client.Calendar;

public record CalendarListRefreshed(List<AccountCalendar> AccountCalendars);
public record CalendarListAdded(AccountCalendar AccountCalendar);
public record CalendarListUpdated(AccountCalendar AccountCalendar);
public record CalendarListDeleted(AccountCalendar AccountCalendar);
