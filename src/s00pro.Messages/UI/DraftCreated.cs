using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Messaging.UI;

public record DraftCreated(MailCopy DraftMail, MailAccount Account) : UIMessageBase<DraftCreated>;
