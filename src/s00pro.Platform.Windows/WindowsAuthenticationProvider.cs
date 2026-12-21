using System;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Platform.Windows;

public sealed class WindowsAuthenticationProvider : IAuthenticationProvider
{
    public IAuthenticator GetAuthenticator(MailProviderType providerType)
        => throw new NotSupportedException(
            $"Interactive authentication for '{providerType}' is not available in this build.");
}