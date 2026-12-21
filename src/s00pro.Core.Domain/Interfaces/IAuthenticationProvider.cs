using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

public interface IAuthenticationProvider
{
    IAuthenticator GetAuthenticator(MailProviderType providerType);
}
