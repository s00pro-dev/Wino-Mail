using System;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Messaging.UI;

public record RefreshUnreadCountsMessage(Guid AccountId) : IUIMessage;
