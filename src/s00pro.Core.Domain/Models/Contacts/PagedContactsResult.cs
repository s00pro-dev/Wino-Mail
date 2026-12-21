using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Models.Contacts;

public record PagedContactsResult(
    IReadOnlyList<AccountContact> Contacts,
    int TotalCount,
    bool HasMore,
    int Offset,
    int PageSize);
