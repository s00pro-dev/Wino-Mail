using s00pro.Calendar.ViewModels.Data;

namespace s00pro.Calendar.Controls;

internal sealed class CalendarDragPackage
{
    public CalendarDragPackage(CalendarItemViewModel calendarItemViewModel)
    {
        CalendarItemViewModel = calendarItemViewModel;
    }

    public CalendarItemViewModel CalendarItemViewModel { get; }
}
