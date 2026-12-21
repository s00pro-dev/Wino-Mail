using System;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Badges;

namespace s00pro.Core.Domain.Interfaces;

/// <summary>
/// Single source of truth for every unread badge s00pro renders.
/// </summary>
public interface IUnreadBadgeService
{
    /// <summary>
    /// Computes the unread total of every mail account together with the folders that produced it.
    /// Callers that need both a total and a destination must use one snapshot rather than counting twice.
    /// </summary>
    Task<UnreadBadgeSnapshot> GetSnapshotAsync();

    /// <summary>
    /// Unread total of a single account, using the folders that account counts.
    /// </summary>
    Task<int> GetAccountUnreadCountAsync(Guid accountId);
}
