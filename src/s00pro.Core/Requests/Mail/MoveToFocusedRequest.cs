using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;

namespace s00pro.Core.Requests.Mail;

public record MoveToFocusedRequest(MailCopy Item, bool MoveToFocused) : MailRequestBase(Item)
{
    public override MailSynchronizerOperation Operation => MailSynchronizerOperation.MoveToFocused;
}

public class BatchMoveToFocusedRequest : BatchCollection<MoveToFocusedRequest>
{
    public BatchMoveToFocusedRequest(IEnumerable<MoveToFocusedRequest> collection) : base(collection)
    {
    }
}
