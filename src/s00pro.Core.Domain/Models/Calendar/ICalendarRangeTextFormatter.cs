namespace s00pro.Core.Domain.Models.Calendar;

public interface ICalendarRangeTextFormatter
{
    string Format(VisibleDateRange range, IDateContextProvider dateContextProvider);
}
