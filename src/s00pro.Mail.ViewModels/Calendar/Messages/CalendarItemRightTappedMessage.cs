using s00pro.Calendar.ViewModels.Data;

namespace s00pro.Calendar.ViewModels.Messages;

public class CalendarItemRightTappedMessage
{
    public CalendarItemRightTappedMessage(CalendarItemViewModel calendarItemViewModel)
    {
        CalendarItemViewModel = calendarItemViewModel;
    }

    public CalendarItemViewModel CalendarItemViewModel { get; }
}
