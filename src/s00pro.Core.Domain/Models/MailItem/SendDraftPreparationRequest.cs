using System.Text.Json.Serialization;
using MimeKit;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Extensions;

namespace s00pro.Core.Domain.Models.MailItem;

public record SendDraftPreparationRequest(MailCopy MailItem,
                                          MailAccountAlias SendingAlias,
                                          MailItemFolder SentFolder,
                                          MailItemFolder DraftFolder,
                                          MailAccountPreferences AccountPreferences,
                                          string Base64MimeMessage)
{
    [JsonIgnore]
    private MimeMessage mime;

    [JsonIgnore]
    public MimeMessage Mime => mime ??= Base64MimeMessage.GetMimeMessageFromBase64();
}
