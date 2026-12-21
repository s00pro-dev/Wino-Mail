using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;

namespace s00pro.Core.Requests.Mail;

public record AlwaysMoveToRequest(MailCopy Item, bool MoveToFocused) : MailRequestBase(Item)
{
    public override MailSynchronizerOperation Operation => MailSynchronizerOperation.AlwaysMoveTo;
}

public class BatchAlwaysMoveToRequest : BatchCollection<AlwaysMoveToRequest>
{
    public BatchAlwaysMoveToRequest(IEnumerable<AlwaysMoveToRequest> collection) : base(collection)
    {
    }
}
