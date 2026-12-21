using s00pro.Calendar.ViewModels;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Android.Views.Settings.CalendarContactsToDo;
using s00pro.Mail.ViewModels;

namespace s00pro.Mail.Android.Views.Settings;

/// <summary>Calendar, People and To Do preferences, and one calendar's settings (iOS SettingsPageRoutes, same pages).</summary>
public static partial class SettingsPageRoutes
{
    static partial void RegisterCalendarContactsToDoPages(AndroidPageRegistry registry)
    {
        const AndroidPageHost host = AndroidPageHost.Settings;

        // The iOS InitializeAsync: OnNavigatedTo, then the option load the page binds to.
        registry.Register<CalendarPreferenceSettingsPageFragment, CalendarPreferenceSettingsPageViewModel>(s00proPage.CalendarPreferenceSettingsPage, host,
            CalendarPreferenceSettingsPageFragment.InitializeAsync);
        registry.Register<CalendarPreferenceSettingsPageFragment, CalendarPreferenceSettingsPageViewModel>(s00proPage.CalendarSettingsPage, host,
            CalendarPreferenceSettingsPageFragment.InitializeAsync);
        registry.Register<CalendarRenderingSettingsPageFragment, CalendarRenderingSettingsPageViewModel>(s00proPage.CalendarRenderingSettingsPage, host);
        registry.Register<ContactsPreferenceSettingsPageFragment, ContactsPreferenceSettingsPageViewModel>(s00proPage.ContactsPreferenceSettingsPage, host,
            static (vm, mode, parameter) => vm.InitializeNavigationAsync(mode, parameter));
        registry.Register<ToDoPreferenceSettingsPageFragment, ToDoPreferenceSettingsPageViewModel>(s00proPage.ToDoPreferenceSettingsPage, host,
            static (vm, mode, parameter) => vm.InitializeNavigationAsync(mode, parameter));

        // Reached from account details and the calendar list with an AccountCalendar or an account id.
        registry.Register<CalendarAccountSettingsPageFragment, CalendarAccountSettingsPageViewModel>(s00proPage.CalendarAccountSettingsPage, host,
            CalendarAccountSettingsPageFragment.InitializeAsync);
    }
}
