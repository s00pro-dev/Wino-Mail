using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Serilog.Core;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Integration.Processors;
using s00pro.Core.Integration;
using s00pro.Core.Services;
using s00pro.Core.Synchronizers.Errors;
using s00pro.Core.Synchronizers.Errors.Gmail;
using s00pro.Core.Synchronizers.Errors.Imap;
using s00pro.Core.Synchronizers.Errors.Outlook;
using s00pro.Core.Synchronizers.ImapSync;
using s00pro.Core.Synchronizers.CalDav;
using s00pro.Core.Synchronizers.CardDav;
using s00pro.Services;

namespace s00pro.Core;

public static class CoreContainerSetup
{
    public static void RegisterCoreServices(this IServiceCollection services)
    {
        var loggerLevelSwitcher = new LoggingLevelSwitch();

        services.AddSingleton(loggerLevelSwitcher);
        services.AddSingleton<ISynchronizerFactory, SynchronizerFactory>();

        // Relay registrations the app manages itself (Gmail watch, Graph subscription). IMAP's builder lives in s00pro.Services.
        services.AddSingleton<s00pro.Core.PushRelay.PushRelayAppManagedRegistrationStore>();
        services.AddSingleton<IPushRelayAppManagedRegistrationStore>(provider => provider.GetRequiredService<s00pro.Core.PushRelay.PushRelayAppManagedRegistrationStore>());
        services.AddSingleton<s00pro.Core.PushRelay.RelayWellKnownCache>(provider => new s00pro.Core.PushRelay.RelayWellKnownCache(provider.GetRequiredService<IPushRelayClient>()));
        services.AddSingleton<IPushRelayMailboxRegistrationBuilder>(provider => new s00pro.Core.PushRelay.GmailPushRelayMailboxRegistrationBuilder(
            provider.GetRequiredService<IAuthenticationProvider>(),
            provider.GetRequiredService<s00pro.Core.PushRelay.RelayWellKnownCache>(),
            provider.GetRequiredService<s00pro.Core.PushRelay.PushRelayAppManagedRegistrationStore>()));
        services.AddSingleton<IPushRelayMailboxRegistrationBuilder>(provider => new s00pro.Core.PushRelay.GraphPushRelayMailboxRegistrationBuilder(
            provider.GetRequiredService<IAuthenticationProvider>(),
            provider.GetRequiredService<s00pro.Core.PushRelay.RelayWellKnownCache>(),
            provider.GetRequiredService<s00pro.Core.PushRelay.PushRelayAppManagedRegistrationStore>()));
        services.AddSingleton<ModeSynchronizerFactory>();
        services.AddSingleton<IMailSynchronizerFactory>(provider => provider.GetRequiredService<ModeSynchronizerFactory>());
        services.AddSingleton<ICalendarSynchronizerFactory>(provider => provider.GetRequiredService<ModeSynchronizerFactory>());
        services.AddSingleton<IContactSynchronizerFactory>(provider => provider.GetRequiredService<ModeSynchronizerFactory>());
        services.AddSingleton<ITaskSynchronizerFactory>(provider => provider.GetRequiredService<ModeSynchronizerFactory>());
        services.AddSingleton<ISynchronizationManager>(provider => SynchronizationManager.Instance);
        services.AddTransient<IApplicationLocalRequestExecutor, ApplicationLocalRequestExecutor>();
        services.AddTransient<SynchronizationManagerInitializer>();
        services.AddSingleton(provider => new ApplicationRuntimeInitialization(
            () => provider.GetRequiredService<IDatabaseService>(),
            () => provider.GetRequiredService<ITranslationService>(),
            () => provider.GetRequiredService<SynchronizationManagerInitializer>(),
            () => provider.GetRequiredService<IKeyboardShortcutService>(),
            () => provider.GetRequiredService<s00pro.Services.AccountProfilePictureMaintenance>(),
            () => provider.GetRequiredService<s00pro.Services.AccountSenderPictureDirectory>(),
            () => provider.GetRequiredService<IPushRelayRegistrationService>(),
            () => provider.GetService<IRelaySocketCoordinator>(),
            () => provider.GetRequiredService<ISyncCoordinator>(),
            () => provider.GetServices<IStartupInitializer>()));
        services.AddSingleton<IApplicationRuntime>(provider => new ApplicationRuntime(
            provider.GetRequiredService<ISynchronizationManager>(),
            provider.GetRequiredService<IAccountService>(),
            provider.GetRequiredService<IPreferencesService>(),
            provider.GetRequiredService<IPlatformCapabilities>(),
            provider.GetRequiredService<CommunityToolkit.Mvvm.Messaging.IMessenger>(),
            provider.GetRequiredService<Is00proLogger>(),
            provider.GetRequiredService<ApplicationRuntimeInitialization>().InitializeAsync,
            provider.GetRequiredService<ApplicationRuntimeInitialization>().RunBackgroundStartupAsync,
            provider.GetRequiredService<ISyncCoordinator>()));

        services.AddTransient<IGmailChangeProcessor, GmailChangeProcessor>();
        services.AddTransient<IImapChangeProcessor, ImapChangeProcessor>();
        services.AddTransient<IOutlookChangeProcessor, OutlookChangeProcessor>();
        services.AddTransient<Is00proRequestProcessor, s00proRequestProcessor>();
        services.AddTransient<Is00proRequestDelegator, s00proRequestDelegator>();
        services.AddTransient<IMailFilterExecutor, MailFilterExecutor>();
        services.AddTransient<IMailFilterProviderService, MailFilterProviderService>();
        services.AddTransient<IProviderFeatureAuthorizationService, ProviderFeatureAuthorizationService>();
        services.AddTransient<IMigrationAccountAuthorizationService, MigrationAccountAuthorizationService>();
        services.AddTransient<IAccountReauthenticationService, AccountReauthenticationService>();
        services.AddTransient<IAccountCapabilityService, AccountCapabilityService>();
        services.AddSingleton<IAppModeReadinessService, AppModeReadinessService>();
        services.AddTransient<IDraftSaveService, DraftSaveService>();
        services.AddSingleton<IDraftUpdateCoordinator, DraftUpdateCoordinator>();
        services.AddTransient<IDraftSyncRetryService, DraftSyncRetryService>();
        services.AddTransient<IMailServerTestService, MailServerTestService>();
        services.AddTransient<IPop3ClientFactory, MailKitPop3ClientFactory>();
        services.AddTransient<ISmtpTransport, MailKitSmtpTransport>();
        services.AddTransient<IAutoDiscoveryService, AutoDiscoveryService>();
        services.AddTransient<IUnsubscriptionService, UnsubscriptionService>();

        services.AddTransient<UnifiedImapSynchronizer>();
        services.AddTransient<ICardDavSynchronizationEngine, CardDavSynchronizationEngine>();
        services.AddTransient<ICalDavSynchronizationEngine, CalDavSynchronizationEngine>();
        services.AddTransient<ICalDavTaskSynchronizationEngine, CalDavTaskSynchronizationEngine>();
        services.AddTransient<ICardDavAddressBookService, CardDavAddressBookService>();
        services.AddTransient<ICardDavContactListService, CardDavContactListService>();

        // Register Outlook error handlers
        services.AddTransient<ObjectCannotBeDeletedHandler>();
        services.AddTransient<DeltaTokenExpiredHandler>();
        services.AddTransient<OutlookRateLimitHandler>();

        // Register Gmail error handlers
        services.AddTransient<GmailAuthenticationFailedHandler>();
        services.AddTransient<GmailQuotaExceededHandler>();
        services.AddTransient<GmailRateLimitHandler>();
        services.AddTransient<GmailHistoryExpiredHandler>();
        // Register shared error handlers
        services.AddTransient<EntityNotFoundHandler>();

        // Register IMAP error handlers
        services.AddTransient<ImapConnectionLostHandler>();
        services.AddTransient<ImapAuthenticationFailedHandler>();
        services.AddTransient<ImapFolderNotFoundHandler>();
        services.AddTransient<ImapProtocolErrorHandler>();

        // Register Outlook auth handlers
        services.AddTransient<OutlookAuthenticationFailedHandler>();

        // Register error handler factories
        services.AddTransient<IOutlookSynchronizerErrorHandlerFactory, OutlookSynchronizerErrorHandlingFactory>();
        services.AddTransient<IGmailSynchronizerErrorHandlerFactory, GmailSynchronizerErrorHandlingFactory>();
        services.AddTransient<IImapSynchronizerErrorHandlerFactory, ImapSynchronizerErrorHandlingFactory>();

        // Register retry executor
        services.AddTransient<IRetryExecutor, RetryExecutor>();
    }
}
