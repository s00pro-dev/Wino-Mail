using System.Collections.Generic;
using MimeKit;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Models.MailItem;

public record NewMailItemPackage(
    MailCopy Copy,
    MimeMessage Mime,
    string AssignedRemoteFolderId,
    IReadOnlyList<AccountContact> ExtractedContacts = null,
    IReadOnlyList<string> CategoryNames = null,
    bool SuppressUiChange = false);
