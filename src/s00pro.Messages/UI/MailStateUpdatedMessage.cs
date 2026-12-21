using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record MailStateUpdatedMessage(
    MailStateChange UpdatedState,
    EntityUpdateSource Source = EntityUpdateSource.Server) : UIMessageBase<MailStateUpdatedMessage>;
