using System;
using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Requests;

namespace s00pro.Core.Requests.Mail;

public record MailCategoryAssignmentRequest(
    MailCopy Item,
    Guid MailCategoryId,
    string CategoryName,
    IReadOnlyList<string> CategoryNames,
    bool IsAssigned) : MailRequestBase(Item), ICustomFolderSynchronizationRequest
{
    public override MailSynchronizerOperation Operation => MailSynchronizerOperation.UpdateCategories;
    public List<Guid> SynchronizationFolderIds => [Item.FolderId];
    public bool ExcludeMustHaveFolders => true;
}

public class BatchMailCategoryAssignmentRequest : BatchCollection<MailCategoryAssignmentRequest>
{
    public BatchMailCategoryAssignmentRequest(IEnumerable<MailCategoryAssignmentRequest> collection) : base(collection)
    {
    }
}
