using System;

namespace s00pro.Messaging.UI;

/// <summary>
/// An account's hover or swipe action overrides changed in settings.
/// </summary>
public record AccountMailActionsUpdated(Guid AccountId) : UIMessageBase<AccountMailActionsUpdated>;
