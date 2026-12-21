using System.Collections.Generic;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Models.Contacts;

public record ContactSynchronizationBatch(
    IReadOnlyList<AccountContact> Upserts,
    IReadOnlyList<string> DeletedRemoteIds,
    string NextDeltaToken);
