#nullable enable
using System;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain.Interfaces;
using s00pro.PushRelay.Socket.Transport;

namespace s00pro.PushRelay.Socket;

public static class RelaySocketServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="Is00proRelaySocketClient"/> and the <see cref="IRelaySocketCoordinator"/> that starts it over the
    /// shared relay services. The head registers an <see cref="IPushRelaySocketKeyStore"/> for its platform first; the
    /// coordinator is started by the application runtime after the relay registration service.
    /// </summary>
    public static IServiceCollection Adds00proRelaySocketClient(this IServiceCollection services, Action<s00proRelaySocketOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new s00proRelaySocketOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<IRelayHubConnectionFactory, SignalRRelayHubConnectionFactory>();
        services.AddSingleton<Is00proRelaySocketClient>(provider => new s00proRelaySocketClient(
            provider.GetRequiredService<IPushRelayTokenProvider>(),
            provider.GetRequiredService<IPushRelayClient>(),
            provider.GetRequiredService<IPushRelayDeviceIdentityStore>(),
            provider.GetRequiredService<IRelayHubConnectionFactory>(),
            provider.GetService<IPushRelaySocketKeyStore>(),
            provider.GetRequiredService<s00proRelaySocketOptions>()));
        services.AddSingleton<IRelaySocketCoordinator>(provider => new RelaySocketCoordinator(
            provider.GetRequiredService<Is00proRelaySocketClient>(),
            provider.GetRequiredService<IPushRelayRegistrationService>(),
            provider.GetRequiredService<IPushRelayNotificationHandler>(),
            provider.GetRequiredService<IPreferencesService>(),
            provider.GetRequiredService<IPlatformCapabilities>()));
        return services;
    }
}
