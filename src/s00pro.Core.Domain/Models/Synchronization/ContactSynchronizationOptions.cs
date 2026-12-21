using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Synchronization;

public class ContactSynchronizationOptions
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public ContactSynchronizationType Type { get; set; }
    public Guid? AddressBookId { get; set; }
}
