using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Messaging.UI;

public record AccountUpdatedMessage(MailAccount Account) : UIMessageBase<AccountUpdatedMessage>;
