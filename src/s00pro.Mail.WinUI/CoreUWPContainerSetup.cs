using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.WinUI.Interfaces;
using s00pro.Mail.WinUI.Services;
using s00pro.Mail.WinUI.Services.WidgetsAndTiles;
using s00pro.Services;
using s00pro.Services.Security;
using s00pro.Platform.Windows;
using s00pro.Platform.Windows.Services;
using s00pro.Platform.Windows.PushRelay;
using s00pro.PushRelay.Socket;
using s00pro.PushRelay.Socket.KeyStores;
using s00pro.Services.PushRelay;
using s00pro.Core.Domain.Models.Platform;

namespace s00pro.Mail.WinUI;

public static class CoreUWPContainerSetup
{
    public static void RegisterCoreUWPServices(this IServiceCollection services)
    {
        services.AddSingleton<IApplicationResourceManager<ResourceDictionary>, ApplicationResourceManager>();
        services.AddSingleton<WinUIDispatcher>();
        services.AddSingleton<IDispatcher>(provider => provider.GetRequiredService<WinUIDispatcher>());

        services.AddSingleton<IUnderlyingThemeService, UnderlyingThemeService>();
        services.AddSingleton<Is00proWindowManager, s00proWindowManager>();
        // Capture the host UI dispatcher before background initialization resolves it.
        services.AddSingleton(new NativeAppService());
        services.AddSingleton<INativeAppService>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<IExternalLauncher>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<IClipboardService>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<IShortcutPlatformService>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<ITaskCompletionSound>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<IWindowsAttachmentPolicyService, WindowsAttachmentPolicyService>();
        services.AddSingleton<IAttachmentPlatformService, WindowsAttachmentPlatformService>();
        services.AddSingleton<IAppMetadataService>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<IUserPresenceStateProvider>(provider => provider.GetRequiredService<NativeAppService>());
        services.AddSingleton<IPreferencesService, PreferencesService>();
        services.AddSingleton<WindowsShellPreferences>();
        services.AddSingleton<ContactPictureThumbnailer>();
        services.AddSingleton<WidgetsAndTilesService>();
        services.AddSingleton<ISecretProtector, DpapiSecretProtector>();
        services.AddSingleton<IApplicationResourceResolver, WindowsApplicationResourceResolver>();
        services.AddSingleton<IStartupIntegrationService, WindowsStartupIntegrationService>();
        services.AddSingleton<IReaderRuntimeService, WindowsReaderRuntimeService>();
        services.AddSingleton<IInstalledBrowserService, WindowsInstalledBrowserService>();
        services.AddSingleton<IMicrophoneService, WindowsMicrophoneService>();
        services.AddSingleton<IPlatformCapabilities>(_ => new PlatformCapabilities(
            Printing: Windows.Graphics.Printing.PrintManager.IsSupported(), PdfExport: true,
            Smime: true, AdditionalWindows: true, Notifications: true, NotificationActions: true,
            StartupIntegration: true, Tray: true, GlobalHotkeys: true, GeneralActivation: true,
            RemoteNotifications: false, KeyboardShortcuts: true, FileBackup: true,
            AppModeTaskbarIdentity: true, PointerHover: true, MailListDensity: true, PresentationDetection: true,
            ConfigurableSyncIntervals: true, BadgeLaunchNavigation: true, WidgetsAndLiveTiles: true,
            AttachmentSecurityCheck: true, VoiceControl: true));
        services.AddSingleton<IPushRelayDeviceIdentityStore, WindowsPushRelayDeviceIdentityStore>();
        services.AddSingleton<IPushRelayDeviceInfo, WindowsPushRelayDeviceInfo>();
        services.AddSingleton<IPushTokenProvider, NullPushTokenProvider>();
        services.AddSingleton<IPushRelayTokenProvider>(provider => new PushRelayTokenProvider());
        services.AddSingleton<IDeviceAttestationProvider, WindowsBoundKeyAttestationProvider>();
        // The desktop socket (s00pro.PushRelay.Socket): the key is a DPAPI-protected file. ApplicationRuntimeInitialization
        // starts the socket after the relay registration in background startup.
        services.AddSingleton<IPushRelaySocketKeyStore, ProtectedFilePushRelaySocketKeyStore>();
        services.Adds00proRelaySocketClient();
        services.AddSingleton<INewThemeService, NewThemeService>();
        services.AddSingleton<IStatePersistanceService, StatePersistenceService>();
        services.AddSingleton<ISmimeCertificateService, SmimeCertificateService>();
        services.AddSingleton<IAuthenticationProvider, WindowsAuthenticationProvider>();
        services.AddSingleton<IAccountCredentialPersistence, NullAccountCredentialPersistence>();

        // One dialog stack, one presentation semaphore: the base interface forwards to the mail dialog service.
        services.AddSingleton<IDialogServiceBase>(provider => provider.GetRequiredService<IMailDialogService>());
        services.AddSingleton<Is00proDialogService>(provider => (Is00proDialogService)provider.GetRequiredService<IMailDialogService>());
        services.AddSingleton<IExternalBrowserAuthenticationPresenter, ExternalBrowserAuthenticationPresenter>();
        services.AddTransient<IConfigurationService, ConfigurationService>();
        services.AddTransient<IFileService, FileService>();
        // Lazy edges break the two constructor cycles in the shell: the window
        // manager reaches the theme service (theme -> window manager).
        services.AddSingleton(provider => new Lazy<IMailDialogService>(provider.GetRequiredService<IMailDialogService>));
        services.AddSingleton(provider => new Lazy<INewThemeService>(provider.GetRequiredService<INewThemeService>));
        services.AddSingleton(provider => new Lazy<Is00proDialogService>(provider.GetRequiredService<Is00proDialogService>));
        services.AddSingleton<INotificationHostClient, NotificationHostClient>();
        services.AddTransient<INotificationBuilder, NotificationBuilder>();
        services.AddSingleton<IWindowsPrintService, PrintService>();

    }
}


