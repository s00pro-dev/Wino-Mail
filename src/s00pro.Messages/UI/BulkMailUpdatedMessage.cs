using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.UI;

public record BulkMailUpdatedMessage(
    IReadOnlyList<MailCopy> UpdatedMails,
    EntityUpdateSource Source = EntityUpdateSource.Server,
    MailCopyChangeFlags ChangedProperties = MailCopyChangeFlags.None) : UIMessageBase<BulkMailUpdatedMessage>;
