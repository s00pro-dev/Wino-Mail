using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Messaging.UI;

public record AccountRemovedMessage(MailAccount Account) : UIMessageBase<AccountRemovedMessage>;
