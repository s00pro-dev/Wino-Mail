using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record MailAddedMessage(MailCopy AddedMail, EntityUpdateSource Source = EntityUpdateSource.Server) : UIMessageBase<MailAddedMessage>;
