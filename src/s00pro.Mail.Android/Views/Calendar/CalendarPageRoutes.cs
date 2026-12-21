using s00pro.Calendar.ViewModels;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Android.Infrastructure;

namespace s00pro.Mail.Android.Views.Calendar;

/// <summary>
/// The Calendar mode's routes (UIKit PhonePageRegistry.Calendar and PadPageRegistry.Calendar): the calendar page is the
/// mode's shell content and takes new ranges in place; the event details are a rendering-frame page (full screen on
/// compact widths, the details pane elsewhere); the event editor is pushed full screen on every width.
/// </summary>
public static class CalendarPageRoutes
{
    public static AndroidPageRegistry RegisterCalendarPages(this AndroidPageRegistry registry)
    {
        registry.Register<CalendarPageFragment, CalendarPageViewModel>(s00proPage.CalendarPage, AndroidPageHost.ShellContent,
            initialize: CalendarPageFragment.InitializeAsync, renavigate: CalendarPageFragment.RenavigateAsync);
        registry.Register<EventDetailsFragment, EventDetailsPageViewModel>(s00proPage.EventDetailsPage, AndroidPageHost.RenderingFrame,
            initialize: EventDetailsFragment.InitializeAsync);
        registry.Register<CalendarEventComposeFragment, CalendarEventComposePageViewModel>(s00proPage.CalendarEventComposePage, AndroidPageHost.Push,
            initialize: static (viewModel, mode, parameter) => viewModel.InitializeNavigationAsync(mode, parameter));
        return registry;
    }
}
