using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Messaging.UI;

public record MailDownloadedMessage(MailCopy DownloadedMail) : UIMessageBase<MailDownloadedMessage>;
