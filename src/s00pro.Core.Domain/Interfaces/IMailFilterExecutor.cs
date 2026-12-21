using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Core.Domain.Interfaces;

public interface IMailFilterExecutor
{
    /// <summary>
    /// Determines whether an incrementally retrieved message has a s00pro-managed action
    /// that will be queued after the current synchronization.
    /// </summary>
    Task<bool> ShouldSuppressNewMessageAsync(
        Guid accountId,
        string sourceRemoteFolderId,
        MailCopy message,
        CancellationToken cancellationToken = default);

    /// <summary>
     /// Evaluates newly inserted provider message IDs and queues s00pro-managed actions.
    /// Returns provider message IDs whose successful planned actions should suppress notifications.
    /// </summary>
    Task<IReadOnlySet<string>> ProcessNewMessagesAsync(
        Guid accountId,
        IEnumerable<string> remoteMessageIds,
        CancellationToken cancellationToken = default);
}
