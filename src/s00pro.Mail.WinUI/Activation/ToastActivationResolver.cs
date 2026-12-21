using Microsoft.Windows.AppNotifications;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.NotificationHost.Contracts;

namespace s00pro.Mail.WinUI.Activation;

internal static class ToastActivationResolver
{
    public static bool TryParse(string? argument, out NotificationArguments toastArguments)
    {
        toastArguments = default!;

        if (string.IsNullOrWhiteSpace(argument))
            return false;

        try
        {
            var parsedArguments = NotificationArguments.Parse(argument);
            if (!ContainsKnownToastKey(parsedArguments))
                return false;

            toastArguments = parsedArguments;
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool ShouldBringToForeground(NotificationArguments toastArguments)
    {
        if (toastArguments.TryGetValue(Constants.ToastStoreUpdateActionKey, out string storeUpdateAction) &&
            storeUpdateAction == Constants.ToastStoreUpdateActionInstall)
        {
            return true;
        }

        if (toastArguments.TryGetValue(Constants.ToastCalendarActionKey, out string calendarAction))
        {
            return calendarAction == Constants.ToastCalendarNavigateAction;
        }

        if (toastArguments.TryGetValue(Constants.ToastDismissActionKey, out string _))
        {
            return false;
        }

        if (toastArguments.TryGetValue(Constants.ToastActionKey, out MailOperation mailAction))
        {
            return mailAction is MailOperation.Navigate or MailOperation.Reply or MailOperation.ReplyAll or MailOperation.Forward;
        }

        return true;
    }

    public static bool TryResolveMode(NotificationArguments toastArguments, out s00proApplicationMode mode)
    {
        mode = s00proApplicationMode.Mail;
        if (!toastArguments.TryGetValue(Constants.ToastModeKey, out string value))
            return false;

        mode = value switch
        {
            Constants.ToastModeMail => s00proApplicationMode.Mail,
            Constants.ToastModeCalendar => s00proApplicationMode.Calendar,
            Constants.ToastModePeople => s00proApplicationMode.Contacts,
            Constants.ToastModeTasks => s00proApplicationMode.Tasks,
            _ => mode
        };

        return value is Constants.ToastModeMail or
            Constants.ToastModeCalendar or
            Constants.ToastModePeople or
            Constants.ToastModeTasks;
    }

    private static bool ContainsKnownToastKey(NotificationArguments toastArguments)
        => toastArguments.TryGetValue(Constants.ToastStoreUpdateActionKey, out string _) ||
           toastArguments.TryGetValue(Constants.ToastCalendarActionKey, out string _) ||
           toastArguments.TryGetValue(Constants.ToastDismissActionKey, out string _) ||
           toastArguments.TryGetValue(Constants.ToastActionKey, out string _) ||
           toastArguments.TryGetValue(Constants.ToastModeKey, out string _) ||
           toastArguments.TryGetValue(WidgetActions.ActionKey, out string _);
}
