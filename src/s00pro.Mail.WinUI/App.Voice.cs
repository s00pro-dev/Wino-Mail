#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.MenuItems;
using s00pro.Core.Domain.Models.Calendar;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Core.Domain.Models.MailItem;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Mail.ViewModels;
using s00pro.Mail.ViewModels.Data;
using s00pro.Messaging.Client.Mails;
using s00pro.Messaging.UI;

namespace s00pro.Mail.WinUI;

/// <summary>
/// The window work of voice plans (<see cref="IAgentPlanHost"/>): the steps that end in front of the user. They follow
/// the notification paths, which already open the shell from the tray and navigate it.
/// </summary>
public partial class App
{
    internal Task OpenVoiceMailAsync(MailCopy mail) => HandleToastNavigationAsync(mail.UniqueId);

    internal Task OpenVoiceEventAsync(s00pro.Core.Domain.Entities.Calendar.CalendarItem calendarItem) => HandleCalendarToastNavigationAsync(calendarItem.Id);

    internal async Task OpenVoiceSearchAsync(MailAccount account, IReadOnlyList<IMailItemFolder> folders, MailSearchCriteria criteria)
    {
        await EnsureMailShellReadyAsync();

        await ExecuteOnActivationUiThreadAsync(async () =>
        {
            var shell = Services.GetRequiredService<MailAppShellViewModel>();
            if (shell.MenuItems.TryGetAccountMenuItem(account.Id, out IAccountMenuItem accountMenuItem))
                await shell.ChangeLoadedAccountAsync(accountMenuItem, navigateInbox: false);

            // The list loads the folder before it can search it; a search sent earlier would be replaced by the load.
            var folderMenuItem = folders
                .Select(folder => shell.MenuItems.TryGetFolderMenuItem(folder.Id, out IBaseFolderMenuItem item) ? item : null)
                .FirstOrDefault(static item => item is not null);
            if (folderMenuItem is null && shell.MenuItems.TryGetSpecialFolderMenuItem(account.Id, SpecialFolderType.Inbox, out var inbox))
                folderMenuItem = inbox;

            if (folderMenuItem is not null)
            {
                var loaded = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                await shell.NavigateFolderAsync(folderMenuItem, loaded);
                await Task.WhenAny(loaded.Task, Task.Delay(TimeSpan.FromSeconds(5)));
            }
        });

        WeakReferenceMessenger.Default.Send(new MailSearchRequested(criteria, folders));
    }

    /// <summary>
    /// Shows the account's Drafts with the new draft selected, which opens it in the composer. The list has already
    /// reacted to the new draft in whatever folder it showed; selecting it there is what keeps the composer open.
    /// </summary>
    internal async Task OpenVoiceDraftAsync(MailAccount account, MailCopy draft)
    {
        await EnsureMailShellReadyAsync();

        var shell = Services.GetRequiredService<MailAppShellViewModel>();
        await ExecuteOnActivationUiThreadAsync(async () =>
        {
            if (shell.MenuItems.TryGetAccountMenuItem(account.Id, out IAccountMenuItem accountMenuItem))
                await shell.ChangeLoadedAccountAsync(accountMenuItem, navigateInbox: false);

            if (shell.MenuItems.TryGetSpecialFolderMenuItem(account.Id, SpecialFolderType.Draft, out var draftFolderMenuItem))
            {
                var loaded = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                await shell.NavigateFolderAsync(draftFolderMenuItem, loaded);
                await Task.WhenAny(loaded.Task, Task.Delay(TimeSpan.FromSeconds(5)));
            }
        });

        WeakReferenceMessenger.Default.Send(new MailItemNavigationRequested(draft.UniqueId, ScrollToItem: true));
    }

    /// <summary>
    /// Brings up the mail shell. Coming from another mode, its activation rebuilds the menu and opens the default
    /// Inbox asynchronously; the assistant's navigation waits for that, or the Inbox replaces it.
    /// </summary>
    private async Task EnsureMailShellReadyAsync()
    {
        var wasMailMode = HasShellWindow()
            && Services.GetRequiredService<IStatePersistanceService>().ApplicationMode == s00proApplicationMode.Mail;

        await EnsureShellWindowAsync(s00proApplicationMode.Mail, activateWindow: true);
        if (wasMailMode)
            return;

        await WaitForShellModeNavigationAsync();
        var initialization = Services.GetRequiredService<MailAppShellViewModel>().NavigationInitialization;
        await Task.WhenAny(initialization, Task.Delay(TimeSpan.FromSeconds(10)));
    }

    internal async Task OpenVoiceEventEditorAsync(CalendarEventComposeNavigationArgs args)
    {
        await EnsureShellWindowAsync(s00proApplicationMode.Calendar, activateWindow: true);
        await WaitForShellModeNavigationAsync();

        await ExecuteOnActivationUiThreadAsync(() =>
        {
            Services.GetRequiredService<INavigationService>().Navigate(s00proPage.CalendarEventComposePage, args);
            return Task.CompletedTask;
        });
    }

    /// <summary>A rule the assistant created, opened in the settings' rule editor.</summary>
    internal Task OpenVoiceMailRuleAsync(Guid accountId, Guid filterId)
        => OpenVoiceSettingsPageAsync(s00proPage.MailFilterEditorPage, new MailFilterEditorNavigationParameter(accountId, filterId));

    /// <summary>
    /// A settings sub-page with its parameter. Navigating to the page itself would open its root page (Manage
    /// Accounts) instead, so the settings page receives it as its activation target.
    /// </summary>
    private async Task OpenVoiceSettingsPageAsync(s00proPage page, object parameter)
    {
        await EnsureShellWindowAsync(s00proApplicationMode.Settings, activateWindow: true);
        await WaitForShellModeNavigationAsync();
        await ExecuteOnActivationUiThreadAsync(() =>
        {
            Services.GetRequiredService<INavigationService>().Navigate(s00proPage.SettingsPage, new SettingsPageActivationContext(page, parameter));
            return Task.CompletedTask;
        });
    }
}
