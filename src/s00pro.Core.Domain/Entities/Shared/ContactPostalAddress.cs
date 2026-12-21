using System;
using SQLite;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Entities.Shared;

public class ContactPostalAddress
{
    [PrimaryKey] public Guid Id { get; set; } = Guid.NewGuid();
    [Indexed] public Guid ContactId { get; set; }
    public ContactPostalAddressKind Kind { get; set; }
    public string PostOfficeBox { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string Region { get; set; }
    public string PostalCode { get; set; }
    public string Country { get; set; }
}
