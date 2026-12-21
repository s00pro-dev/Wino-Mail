using System;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.ViewModels;
using s00pro.Mail.ViewModels;

namespace s00pro.Shell.ViewModels;

/// <summary>Lazy composition factories supplied by the application host.</summary>
public sealed class ShellMenuProviderResolver(
    Func<IMailShellClient> mail,
    Func<ICalendarShellClient> calendar,
    Func<ContactsPageViewModel> contacts,
    Func<ToDoPageViewModel> tasks,
    Func<SettingsMenuProvider> settings) : IShellMenuProviderResolver
{
    public IShellMenuProvider Resolve(s00proApplicationMode mode)
        => mode switch
        {
            s00proApplicationMode.Mail => mail(),
            s00proApplicationMode.Calendar => calendar(),
            s00proApplicationMode.Contacts => contacts(),
            s00proApplicationMode.Tasks => tasks(),
            s00proApplicationMode.Settings => settings(),
            _ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
        };
}
