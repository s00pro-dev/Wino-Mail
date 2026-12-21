using System;
using SQLite;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Entities.Shared;

public class AccountProviderFeature
{
    [PrimaryKey]
    public Guid Id { get; set; }
    public Guid MailAccountId { get; set; }
    public ProviderFeature Feature { get; set; }
    public ProviderFeatureAuthorizationState AuthorizationState { get; set; }
    public DateTime EnabledAtUtc { get; set; }
    public DateTime? LastAuthorizedAtUtc { get; set; }
}
