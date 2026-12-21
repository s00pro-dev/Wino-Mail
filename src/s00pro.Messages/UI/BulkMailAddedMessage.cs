using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record BulkMailAddedMessage(IReadOnlyList<MailCopy> AddedMails, EntityUpdateSource Source = EntityUpdateSource.Server) : UIMessageBase<BulkMailAddedMessage>;
