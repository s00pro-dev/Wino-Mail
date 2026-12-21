using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Messaging.UI;

public record DraftFailed(MailCopy DraftMail, MailAccount Account) : UIMessageBase<DraftFailed>;
