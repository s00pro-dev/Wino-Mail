using s00pro.Calendar.ViewModels.Data;

namespace s00pro.Calendar.ViewModels.Messages;

public class CalendarItemDoubleTappedMessage
{
    public CalendarItemDoubleTappedMessage(CalendarItemViewModel calendarItemViewModel)
    {
        CalendarItemViewModel = calendarItemViewModel;
    }

    public CalendarItemViewModel CalendarItemViewModel { get; }
}
