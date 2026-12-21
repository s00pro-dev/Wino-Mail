using s00pro.Calendar.ViewModels.Data;
namespace s00pro.Calendar.ViewModels.Messages;

public class CalendarItemTappedMessage
{
    public CalendarItemTappedMessage(CalendarItemViewModel calendarItemViewModel)
    {
        CalendarItemViewModel = calendarItemViewModel;
    }

    public CalendarItemViewModel CalendarItemViewModel { get; }
}
