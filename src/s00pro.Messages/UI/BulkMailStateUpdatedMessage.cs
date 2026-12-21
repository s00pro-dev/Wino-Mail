using System.Collections.Generic;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record BulkMailStateUpdatedMessage(
    IReadOnlyList<MailStateChange> UpdatedStates,
    EntityUpdateSource Source = EntityUpdateSource.Server) : UIMessageBase<BulkMailStateUpdatedMessage>;
