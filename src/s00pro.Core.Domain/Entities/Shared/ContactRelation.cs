using System;
using SQLite;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Entities.Shared;

public class ContactRelation
{
    [PrimaryKey] public Guid Id { get; set; } = Guid.NewGuid();
    [Indexed] public Guid ContactId { get; set; }
    public ContactRelationKind Kind { get; set; }
    public string Name { get; set; }
    public int Order { get; set; }
}
