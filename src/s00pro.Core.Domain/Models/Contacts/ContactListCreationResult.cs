using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Models.Contacts;

/// <summary>The name and owning account picked for a new contact list.</summary>
public sealed record ContactListCreationResult(string Name, MailAccount Account);
