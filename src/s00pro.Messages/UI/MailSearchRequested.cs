using System.Collections.Generic;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Core.Domain.Models.MailItem;

namespace s00pro.Messaging.UI;

/// <summary>Asks the open mail list to run a search over <paramref name="Folders"/>, as if the user had typed it.</summary>
public sealed record MailSearchRequested(MailSearchCriteria Criteria, IReadOnlyList<IMailItemFolder> Folders);
