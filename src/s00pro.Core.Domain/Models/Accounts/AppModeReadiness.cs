#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Accounts;

/// <summary>
/// The result of asking whether an app mode is usable right now.
/// <paramref name="AttentionAccount"/> is the account the user should sign in to when the
/// state is <see cref="AppModeReadinessState.SignInRequired"/>.
/// </summary>
public sealed record AppModeReadiness(
    s00proApplicationMode Mode,
    AppModeReadinessState State,
    MailAccount? AttentionAccount = null)
{
    public bool IsReady => State == AppModeReadinessState.Ready;

    public static AppModeReadiness Ready(s00proApplicationMode mode) => new(mode, AppModeReadinessState.Ready);

    /// <summary>
    /// Whether an account has the mode turned on. Calendar counts a local-only calendar
    /// (enabled without provider access) the same way the calendar pane does.
    /// </summary>
    public static bool IsModeEnabled(MailAccount account, s00proApplicationMode mode)
    {
        if (account == null)
            return false;

        return mode switch
        {
            s00proApplicationMode.Mail => account.IsMailAccessGranted,
            s00proApplicationMode.Calendar => account.IsCalendarAccessEnabled || account.IsCalendarAccessGranted,
            s00proApplicationMode.Contacts => account.IsContactAccessEnabled,
            s00proApplicationMode.Tasks => account.IsTaskAccessEnabled,
            _ => true
        };
    }

    /// <summary>Whether the account needs the user to sign in again before the mode can load.</summary>
    public static bool NeedsSignIn(MailAccount account, s00proApplicationMode mode)
    {
        if (account == null)
            return false;

        if (account.AttentionReason is AccountAttentionReason.InvalidCredentials or AccountAttentionReason.CertificateValidationFailed)
            return true;

        return mode switch
        {
            // A local-backed mode never needs a provider sign-in, even with a stale flag.
            s00proApplicationMode.Contacts => account.IsContactReauthorizationRequired &&
                                            account.ContactIntegrationSource != AccountIntegrationSource.Local,
            s00proApplicationMode.Tasks => account.IsTaskReauthorizationRequired &&
                                         account.TaskIntegrationSource != AccountIntegrationSource.Local,
            _ => false
        };
    }

    /// <summary>
    /// Pure evaluation shared by every mode.
    /// </summary>
    /// <param name="mode">The mode being evaluated. Settings is always ready.</param>
    /// <param name="accounts">Every local account.</param>
    /// <param name="hasModeData">
    /// Whether an account already has something the mode works with: folders, calendars,
    /// task lists or an address book.
    /// </param>
    public static AppModeReadiness Evaluate(
        s00proApplicationMode mode,
        IReadOnlyCollection<MailAccount> accounts,
        Func<MailAccount, bool> hasModeData)
    {
        if (mode == s00proApplicationMode.Settings)
            return Ready(mode);

        if (accounts == null || accounts.Count == 0)
            return new AppModeReadiness(mode, AppModeReadinessState.NoAccounts);

        var enabledAccounts = accounts.Where(account => IsModeEnabled(account, mode)).ToList();
        if (enabledAccounts.Count == 0)
            return new AppModeReadiness(mode, AppModeReadinessState.FeatureDisabled);

        if (hasModeData == null || enabledAccounts.Any(hasModeData))
            return Ready(mode);

        // Nothing to work with yet. A sign-in the user can do is more useful than waiting.
        var signInAccount = enabledAccounts.FirstOrDefault(account => NeedsSignIn(account, mode));
        if (signInAccount != null)
            return new AppModeReadiness(mode, AppModeReadinessState.SignInRequired, signInAccount);

        return new AppModeReadiness(mode, AppModeReadinessState.WaitingForSynchronization);
    }
}
