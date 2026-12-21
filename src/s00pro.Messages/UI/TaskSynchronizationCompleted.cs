using System;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Messaging.UI;

public record TaskSynchronizationCompleted(Guid AccountId, SynchronizationCompletedState Result) : IClientMessage, IUIMessage;
