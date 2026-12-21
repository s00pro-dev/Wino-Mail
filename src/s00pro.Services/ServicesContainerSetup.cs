using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using s00pro.Core.Domain.Interfaces;
using s00pro.Services.PushRelay;
using CommunityToolkit.Mvvm.Messaging;
using s00pro.Services.CalDav;
using s00pro.Services.CardDav;
using s00pro.Services.Dav;

namespace s00pro.Services;

public static class ServicesContainerSetup
{
    public static void RegisterSharedServices(this IServiceCollection services)
    {
        services.AddSingleton<s00pro.Core.Domain.Models.MailItem.DraftUpdateRegistry>();
        services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
        services.AddSingleton<ITranslationService, TranslationService>();
        services.AddSingleton<IDatabaseSchemaService, DatabaseSchemaService>();
        services.AddSingleton<IMigrationClock, SystemMigrationClock>();
        services.AddSingleton<IAuthenticationTokenMigrationService, AuthenticationTokenMigrationService>();
        services.AddSingleton<IMigrationCoordinator, DatabaseMigrationCoordinator>();
        services.AddSingleton<IDatabaseService, DatabaseService>();

        services.AddSingleton<IApplicationConfiguration, ApplicationConfiguration>();
        services.AddSingleton<Is00proLogger, s00proLogger>();
        services.AddSingleton<INotificationPolicyService, NotificationPolicyService>();
        services.AddSingleton<IActivationStateService, ActivationStateService>();
        services.AddSingleton<IMimeFileService, MimeFileService>();
        services.AddSingleton<IAttachmentFileService, AttachmentFileService>();
        services.AddSingleton<ICalendarIcsFileService, CalendarIcsFileService>();
        services.AddSingleton<IActivationFileImportService, ActivationFileImportService>();
        // A platform head that lists browsers registers its own IInstalledBrowserService, which wins over this one.
        services.TryAddSingleton<IInstalledBrowserService, UnsupportedInstalledBrowserService>();
        services.AddSingleton<ILinkBrowserService, LinkBrowserService>();
        // Needs the platform INotificationBuilder; each head starts it once its shell is running.
        services.AddSingleton<ICalendarReminderServer, CalendarReminderServer>();
        // Needs the head's INotificationResponseNavigator (ViewModels layer) and platform INotificationBuilder.
        services.AddTransient<INotificationResponseService, s00pro.Services.Notifications.NotificationResponseService>();

        services.AddTransient<ICalendarService, CalendarService>();
        services.AddTransient<IMailService, MailService>();
        services.AddTransient<IPop3PersistenceService, Pop3PersistenceService>();
        services.AddTransient<IMailCategoryService, MailCategoryService>();
        services.AddTransient<IMailFilterService, MailFilterService>();
        services.AddTransient<IAccountProviderFeatureService, AccountProviderFeatureService>();
        services.AddTransient<ISentMailReceiptService, SentMailReceiptService>();
        services.AddTransient<IFolderService, FolderService>();
        services.AddTransient<IUnreadBadgeService, UnreadBadgeService>();
        services.AddTransient<IAccountService, AccountService>();
        services.AddTransient<IServerCertificateTrustService, ServerCertificateTrustService>();
        services.AddTransient<IContactService, ContactService>();
        services.AddTransient<IContactQueryService>(provider => provider.GetRequiredService<IContactService>());
        services.AddTransient<IRecipientHistoryService, RecipientHistoryService>();
        services.AddTransient<IRemoteContentRuleStore, RemoteContentRuleStore>();
        services.AddSingleton<IRemoteContentSessionService, RemoteContentSessionService>();
        services.AddTransient<IRemoteContentPolicyService, RemoteContentPolicyService>();
        services.AddSingleton<ILinkSanitizer, LinkSanitizer>();
        services.AddTransient<IRecipientSuggestionService, RecipientSuggestionService>();
        services.AddTransient<ITaskService, TaskService>();
        services.AddTransient<ITaskQueryService>(provider => provider.GetRequiredService<ITaskService>());
        services.AddTransient<ISignatureService, SignatureService>();
        services.AddTransient<IEmailTemplateService, EmailTemplateService>();
        services.AddTransient<IContextMenuItemService, ContextMenuItemService>();
        services.AddSingleton<IKnownImapProviderCatalogLoader, KnownImapProviderCatalogLoader>();
        services.AddSingleton<IKnownImapProviderCatalog, EmbeddedKnownImapProviderCatalog>();
        services.AddTransient<ISpecialImapProviderConfigResolver, SpecialImapProviderConfigResolver>();
        services.AddSingleton<IKeyboardShortcutService, KeyboardShortcutService>();
        RegisterPushRelayServices(services);
        services.AddSingleton<ISyncSnapshotKeyService, SyncSnapshotKeyService>();
        services.AddSingleton<IPictureStorageService, PictureStorageService>();
        services.AddSingleton<IThumbnailService, ThumbnailService>();
        services.AddSingleton<AccountProfilePictureMaintenance>();
        services.AddSingleton<AccountSenderPictureDirectory>();

        services.AddSingleton<IDavTransport>(provider => new DavTransport(provider.GetRequiredService<IServerCertificateTrustService>()));
        services.AddSingleton<IDavMultistatusReader, DavMultistatusReader>();
        services.AddSingleton<IDavResponseHandler, DavResponseHandler>();
        services.AddSingleton<IDavCredentialStore, DavCredentialStore>();
        services.AddSingleton<IVCardCodec, VCardCodec>();
        services.AddTransient<ICardDavSynchronizationStore, CardDavSynchronizationStore>();
        services.AddTransient<ICardDavClient, CardDavClient>();
        services.AddTransient<ICalDavClient>(provider => new CalDavClient(
            provider.GetRequiredService<IDavTransport>(),
            provider.GetRequiredService<IDavResponseHandler>()));
        services.AddSingleton<ICalDavStateStore, CalDavStateStore>();
        services.AddTransient<ICalendarCapabilityService, CalendarCapabilityService>();
        services.AddSingleton<IWhatsNewService, WhatsNewService>();

        // One owner for sync mode, per-account live coverage, intervals, catch-ups and relay retries. It is also the
        // IRelayHealth the shell binds; the socket coordinator stays the raw input underneath it.
        services.AddSingleton<ISyncCoordinator>(provider => new Synchronization.SyncCoordinator(
            provider.GetRequiredService<IPreferencesService>(),
            provider.GetRequiredService<IPlatformCapabilities>(),
            provider.GetRequiredService<IAccountService>(),
            provider.GetRequiredService<IPushRelayRegistrationService>(),
            provider.GetRequiredService<ISynchronizationManager>(),
            provider.GetRequiredService<IMessenger>(),
            provider.GetRequiredService<ITaskService>(),
            provider.GetService<IRelaySocketCoordinator>()));
        services.AddSingleton<IRelayHealth>(provider => provider.GetRequiredService<ISyncCoordinator>());
    }

    /// <summary>
    /// Live notifications through s00proRelay. The platform adapters (<see cref="IPushRelayDeviceIdentityStore"/>,
    /// <see cref="IPushRelayDeviceInfo"/>, <see cref="IPushTokenProvider"/>) come from the heads and are optional:
    /// without them the registration service reports <c>UnsupportedPlatform</c> and sends nothing.
    /// </summary>
    private static void RegisterPushRelayServices(IServiceCollection services)
    {
        services.AddSingleton<IPushRelayDeviceCredentialStore>(provider =>
            provider.GetService<ISecureItemStore>() is { } secureItems
                ? new SecureItemPushRelayDeviceCredentialStore(secureItems)
                : new ProtectedFilePushRelayDeviceCredentialStore(provider.GetRequiredService<ISecretProtector>(), provider.GetRequiredService<IApplicationConfiguration>()));
        services.AddSingleton<IPushRelayClient>(provider => new PushRelayClient(new PushRelayTokenProvider(null)));
        services.AddSingleton<IPushRelayStateStore>(provider => new ConfigurationPushRelayStateStore(provider.GetRequiredService<IConfigurationService>()));
        services.AddSingleton<IPushRelayMailboxRegistrationBuilder>(provider => new ImapPushRelayMailboxRegistrationBuilder(
            provider.GetRequiredService<IAccountService>(), provider.GetService<IPushRelayDeviceInfo>()));
        services.AddSingleton<IPushRelayRegistrationService>(provider => new PushRelayRegistrationService(
            provider.GetRequiredService<IPushRelayClient>(),
            provider.GetRequiredService<IPushRelayTokenProvider>(),
            provider.GetRequiredService<IPushRelayStateStore>(),
            provider.GetRequiredService<IAccountService>(),
            provider.GetServices<IPushRelayMailboxRegistrationBuilder>(),
            provider.GetRequiredService<IPlatformCapabilities>(),
            provider.GetRequiredService<IAppMetadataService>(),
            provider.GetService<ITranslationService>(),
            provider.GetService<IMessenger>(),
            provider.GetService<IPushRelayDeviceIdentityStore>(),
            provider.GetService<IPushRelayDeviceInfo>(),
            provider.GetService<IPushTokenProvider>(),
            socketKeys: provider.GetService<IPushRelaySocketKeyStore>(),
            preferences: provider.GetService<IPreferencesService>()));
        // Lazy, so the profile service (which signs the relay device out) is never built around the relay graph.
        services.AddSingleton<Func<IPushRelayRegistrationService>>(provider => () => provider.GetRequiredService<IPushRelayRegistrationService>());
        services.AddSingleton<IRelayAlertCoverage>(new RelayAlertCoverage());
        services.AddSingleton<IPushRelayNotificationHandler>(provider => new PushRelayNotificationHandler(
            provider.GetRequiredService<IPushRelayRegistrationService>(),
            provider.GetRequiredService<IAccountService>(),
            () => provider.GetRequiredService<IApplicationRuntime>(),
            () => provider.GetService<INotificationBuilder>(),
            provider.GetService<IPushRelayAppManagedRegistrationStore>(),
            provider.GetRequiredService<IRelayAlertCoverage>(),
            provider.GetService<IPushRelayDeviceInfo>(),
            provider.GetService<IPushRelayClient>()));
    }
}
