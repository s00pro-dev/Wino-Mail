using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

// Raised when the account's mail cache is reset.
public record AccountCacheResetMessage(Guid AccountId, AccountCacheResetReason Reason) : UIMessageBase<AccountCacheResetMessage>;
