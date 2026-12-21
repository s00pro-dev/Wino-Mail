using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace s00pro.Core.Domain.Models.Accounts;

/// <summary>Stub DTO for sync snapshot mailbox data.</summary>
[JsonSerializable(typeof(List<UserMailboxSyncItemDto>))]
public sealed record UserMailboxSyncItemDto(
    string Address,
    string? DisplayName,
    int MessageCount);
