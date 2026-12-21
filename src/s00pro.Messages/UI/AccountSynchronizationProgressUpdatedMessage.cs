using s00pro.Core.Domain.Models.Synchronization;

namespace s00pro.Messaging.UI;

/// <summary>
/// Reports back the account synchronization progress.
/// </summary>
public record AccountSynchronizationProgressUpdatedMessage(AccountSynchronizationProgress Progress)
    : UIMessageBase<AccountSynchronizationProgressUpdatedMessage>;
