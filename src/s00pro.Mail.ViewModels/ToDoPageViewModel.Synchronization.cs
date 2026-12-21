using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Extensions;
using s00pro.Core.Domain.Models.Synchronization;
using s00pro.Core.Services;

namespace s00pro.Mail.ViewModels;

/// <summary>
/// To Do's half of the shell title bar synchronization button. Scoped to the accounts the
/// page can actually synchronize tasks for, with the progress read out of
/// <see cref="SynchronizationManager"/> rather than mirrored here.
/// </summary>
public partial class ToDoPageViewModel
{
    public bool IsSynchronizationSupported => true;

    public bool CanSynchronize => TaskAccountIds.Count > 0 && !SynchronizationState.IsSynchronizing;

    public ShellSynchronizationState SynchronizationState
        => ShellSynchronizationStateReader.Read(TaskAccountIds, SynchronizationProgressCategory.Tasks);

    public string SynchronizationDescription => Translator.TitleBar_Sync_TasksDescription;

    public string SynchronizationToolTip => Translator.TitleBar_Sync_TasksToolTip;

    public async Task SynchronizeAsync()
    {
        await Synchronize();
        RefreshShellSynchronizationState();
    }

    /// <summary>
    /// Mirrors the account filter <see cref="Synchronize"/> applies, so the button never
    /// reports progress for an account it would refuse to synchronize.
    /// </summary>
    private IReadOnlyList<Guid> TaskAccountIds
        => Accounts
            .Where(CanSynchronizeTasks)
            .Select(account => account.Id)
            .ToList();

    /// <summary>
    /// Provider-backed To Do with its consent in place. An account waiting for a sign-in is left
    /// to its Fix account entry, because synchronizing it can only fail.
    /// </summary>
    private static bool CanSynchronizeTasks(MailAccount account)
        => account.TaskIntegrationSource != AccountIntegrationSource.Local &&
           account.IsTaskAccessGranted &&
           !account.IsTaskReauthorizationRequired &&
           !account.RequiresAttention(s00proApplicationMode.Tasks);

    internal void RefreshShellSynchronizationState()
    {
        OnPropertyChanged(nameof(CanSynchronize));
        OnPropertyChanged(nameof(SynchronizationState));
        OnPropertyChanged(nameof(SynchronizationDescription));
        OnPropertyChanged(nameof(SynchronizationToolTip));
    }
}
