using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Reader;

public sealed record BlockedRemoteResource(string Host, string Url, BlockedResourceReason Reason);
