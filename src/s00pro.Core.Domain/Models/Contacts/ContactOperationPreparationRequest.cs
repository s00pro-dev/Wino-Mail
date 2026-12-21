using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Contacts;

public record ContactOperationPreparationRequest(
    ContactSynchronizerOperation Operation,
    AccountContact Contact,
    AccountContact OriginalContact = null,
    byte[] Photo = null);
