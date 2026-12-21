using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Messaging.UI;

public record AccountCreatedMessage(MailAccount Account) : UIMessageBase<AccountCreatedMessage>;
