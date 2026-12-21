using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Models.Calendar;

public class CalendarPickerAccountGroup
{
    public MailAccount Account { get; set; } = null!;
    public List<AccountCalendar> Calendars { get; set; } = [];
}
