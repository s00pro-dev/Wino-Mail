using s00pro.Core.Domain.Models.Authentication;

namespace s00pro.Core.Domain.Interfaces;

public interface IAuthenticatorConfig
{
    string ApplicationDisplayName => "s00pro Mail";
    string OutlookAuthenticatorClientId { get; }
    string[] GetOutlookScopes(ProviderAuthorizationRequest request);
    string GmailAuthenticatorClientId { get; }
    string[] GetGmailScopes(ProviderAuthorizationRequest request);
    string GmailTokenStoreIdentifier { get; }
    string GmailTokenStorePath { get; }
}
