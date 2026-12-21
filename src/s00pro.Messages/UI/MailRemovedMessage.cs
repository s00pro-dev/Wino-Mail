using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record MailRemovedMessage(MailCopy RemovedMail, EntityUpdateSource Source = EntityUpdateSource.Server) : UIMessageBase<MailRemovedMessage>;
