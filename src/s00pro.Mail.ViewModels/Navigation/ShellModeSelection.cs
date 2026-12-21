#nullable enable

using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.ViewModels.Navigation;

/// <summary>Which mode the shell shows for an account event, shared by every head's shell policy.</summary>
public static class ShellModeSelection
{
    /// <summary>The first mode the new account provides, in the order Mail, Calendar, Tasks, Contacts.</summary>
    public static s00proApplicationMode ForCreatedAccount(MailAccount account)
        => account.IsMailAccessGranted ? s00proApplicationMode.Mail
            : account.IsCalendarAccessGranted ? s00proApplicationMode.Calendar
            : account.IsTaskAccessGranted ? s00proApplicationMode.Tasks
            : s00proApplicationMode.Contacts;
}
