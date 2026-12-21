using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MimeKit;
using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Core.Domain.Interfaces;

public interface ISentMailReceiptService
{
    Task PopulateReceiptStateAsync(MailCopy mailCopy);
    Task PopulateReceiptStatesAsync(IReadOnlyCollection<MailCopy> mailCopies);
    Task TrackSentMailAsync(MailCopy mailCopy, MimeMessage mimeMessage = null);
    Task ProcessIncomingReceiptAsync(MailCopy receiptMail, MimeMessage mimeMessage);
}
