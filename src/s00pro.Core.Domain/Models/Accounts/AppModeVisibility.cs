#nullable enable
using System.Collections.Generic;
using System.Linq;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Accounts;

/// <summary>
/// Which app modes the footer switcher offers. <see cref="AvailableModes"/> are the modes at
/// least one account provides; <see cref="VisibleModes"/> removes the ones the user hid.
/// Settings is never part of either list because it is always reachable.
/// </summary>
public sealed record AppModeVisibility(
    IReadOnlyList<s00proApplicationMode> AvailableModes,
    IReadOnlyList<s00proApplicationMode> VisibleModes)
{
    public static readonly s00proApplicationMode[] SwitchableModes =
    [
        s00proApplicationMode.Mail,
        s00proApplicationMode.Calendar,
        s00proApplicationMode.Contacts,
        s00proApplicationMode.Tasks
    ];

    public static readonly AppModeVisibility MailOnly = new(new[] { s00proApplicationMode.Mail }, new[] { s00proApplicationMode.Mail });

    public static readonly AppModeVisibility All = new(SwitchableModes, SwitchableModes);

    public s00proApplicationMode FallbackMode => VisibleModes[0];

    public bool IsAvailable(s00proApplicationMode mode)
        => mode == s00proApplicationMode.Settings || AvailableModes.Contains(mode);

    public bool IsVisible(s00proApplicationMode mode)
        => mode == s00proApplicationMode.Settings || VisibleModes.Contains(mode);

    /// <summary>
    /// A mode can be hidden while another one stays visible; the last one always shows.
    /// </summary>
    public bool CanHide(s00proApplicationMode mode)
        => IsVisible(mode) && mode != s00proApplicationMode.Settings && VisibleModes.Count > 1;

    public static AppModeVisibility Evaluate(
        IReadOnlyCollection<MailAccount>? accounts,
        IReadOnlyCollection<s00proApplicationMode>? hiddenModes)
    {
        if (accounts == null || accounts.Count == 0)
            return MailOnly;

        var available = SwitchableModes
            .Where(mode => accounts.Any(account => AppModeReadiness.IsModeEnabled(account, mode)))
            .ToList();

        if (available.Count == 0)
            return MailOnly;

        var visible = hiddenModes == null
            ? available
            : available.Where(mode => !hiddenModes.Contains(mode)).ToList();

        if (visible.Count == 0)
            visible = [available[0]];

        return new AppModeVisibility(available, visible);
    }

    public bool Equals(AppModeVisibility? other)
        => other != null &&
           AvailableModes.SequenceEqual(other.AvailableModes) &&
           VisibleModes.SequenceEqual(other.VisibleModes);

    public override int GetHashCode()
    {
        var hash = new System.HashCode();

        foreach (var mode in AvailableModes)
            hash.Add(mode);

        foreach (var mode in VisibleModes)
            hash.Add(mode);

        return hash.ToHashCode();
    }
}
