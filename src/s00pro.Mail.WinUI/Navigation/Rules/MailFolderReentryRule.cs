#nullable enable

using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Mail.ViewModels.Messages;
using s00pro.Messaging.Client.Mails;

namespace s00pro.Mail.WinUI.Navigation.Rules;

/// <summary>
/// Selecting another folder while the mail list is already on screen must not rebuild the
/// page. The list reloads for the new folder and the reading pane is released instead.
/// </summary>
public sealed class MailFolderReentryRule : INavigationReentryRule
{
    public s00proPage Page => s00proPage.MailListPage;

    public ReentryDecision Evaluate(NavigationContext context)
    {
        if (!context.IsTargetActive || context.Parameter is not NavigateMailFolderEventArgs folderArgs)
            return ReentryDecision.Navigate();

        return ReentryDecision.HandleInPlace(() =>
        {
            WeakReferenceMessenger.Default.Send(
                new ActiveMailFolderChangedEvent(folderArgs.BaseFolderMenuItem, folderArgs.FolderInitLoadAwaitTask));
            WeakReferenceMessenger.Default.Send(new DisposeRenderingFrameRequested());
        });
    }
}
