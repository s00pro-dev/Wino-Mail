using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.CardDav;

public sealed class DavAuthenticationProfile
{
    public DavAuthenticationKind Kind { get; init; } = DavAuthenticationKind.Basic;
    public string Username { get; init; }
    public string Password { get; init; }
    public string BearerToken { get; init; }
    public DavEndpointTrust EndpointTrust { get; init; }
}
