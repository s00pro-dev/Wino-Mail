using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record AccountSynchronizationCompleted(Guid AccountId, SynchronizationCompletedState Result, Guid? SynchronizationTrackingId, MailSynchronizationType Type)
    : UIMessageBase<AccountSynchronizationCompleted>;
