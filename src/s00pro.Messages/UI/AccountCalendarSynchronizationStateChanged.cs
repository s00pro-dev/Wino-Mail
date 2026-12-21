using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

/// <summary>
/// Emitted when calendar synchronization state for an account changes.
/// </summary>
public record AccountCalendarSynchronizationStateChanged(
    Guid AccountId,
    CalendarSynchronizationType SynchronizationType,
    bool IsSynchronizationInProgress,
    string SynchronizationStatus = "") : UIMessageBase<AccountCalendarSynchronizationStateChanged>;
