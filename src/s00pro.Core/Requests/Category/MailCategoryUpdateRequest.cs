using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;

namespace s00pro.Core.Requests.Category;

public record MailCategoryUpdateRequest(
    MailCategory Category,
    string PreviousName,
    string PreviousRemoteId,
    IReadOnlyList<MailCategoryMessageUpdateTarget> AffectedMessages = null) : CategoryRequestBase(Category.MailAccountId)
{
    public override CategorySynchronizerOperation Operation => CategorySynchronizerOperation.UpdateCategory;
}
