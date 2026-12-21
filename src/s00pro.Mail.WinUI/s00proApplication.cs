using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.Windows.Globalization;
using Nito.AsyncEx;
using Serilog;
using Windows.ApplicationModel.Activation;
using Windows.ApplicationModel.Core;
using Windows.Foundation.Metadata;
using Windows.Storage;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Translations;
using s00pro.Core.Services;
using s00pro.Mail.Controls.ContactPicture;
using s00pro.Mail.WinUI.Interfaces;
using s00pro.Messaging.Client.Shell;
using s00pro.Services;
using WinRT;
using WinUIEx;

namespace s00pro.Mail.WinUI;

public abstract class s00proApplication : Application, IRecipient<LanguageChanged>
{
    public new static s00proApplication Current => (s00proApplication)Application.Current;
    public const string s00proLaunchLogPrefix = "[s00pro Launch] ";

    public IServiceProvider Services { get; }
    protected Is00proLogger LogInitializer { get; }
    protected IApplicationConfiguration AppConfiguration { get; }
    public INewThemeService NewThemeService { get; }
    public IUnderlyingThemeService UnderlyingThemeService { get; }
    public IThumbnailService ThumbnailService { get; }
    protected IDatabaseService DatabaseService { get; }
    protected ITranslationService TranslationService { get; }
    private readonly Is00proWindowManager _windowManager;

    public static WindowEx? MainWindow { get; set; }

    private static string SafeLocalFolderPath()
    {
        try { return ApplicationData.Current.LocalFolder.Path; }
        catch (InvalidOperationException)
        {
            return EnsureFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "s00proMail"));
        }
    }

    private static string SafeTempFolderPath()
    {
        try { return ApplicationData.Current.TemporaryFolder.Path; }
        catch (InvalidOperationException)
        {
            return Path.GetTempPath();
        }
    }

    private static string SafePublisherCacheFolderPath(string name)
    {
        try { return ApplicationData.Current.GetPublisherCacheFolder(name).Path; }
        catch (InvalidOperationException)
        {
            return EnsureFolder(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "s00proMail", "PublisherCache", name));
        }
    }

    private static string EnsureFolder(string path)
    {
        try { Directory.CreateDirectory(path); } catch { }
        return path;
    }

    protected s00proApplication()
    {
        ConfigurePrelaunch();

        Services = ConfigureServices();

        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        UnhandledException += OnAppUnhandledException;

        AppConfiguration = Services.GetRequiredService<IApplicationConfiguration>();

        // Make sure the paths are setup on app start.
        AppConfiguration.ApplicationDataFolderPath = SafeLocalFolderPath();
        var releaseIdentity = s00pro.NotificationHost.Contracts.ReleaseIdentity.Current;
        var configuration = (ApplicationConfiguration)AppConfiguration;
        configuration.AllowLegacyDataMigration = releaseIdentity.AllowsLegacyMigration;
        configuration.ApplicationDisplayName = releaseIdentity.DisplayNames["Mail"];
        AppConfiguration.PublisherSharedFolderPath = releaseIdentity.AllowsLegacyMigration
            ? SafePublisherCacheFolderPath(ApplicationConfiguration.SharedFolderName)
            : string.Empty;
        AppConfiguration.ApplicationTempFolderPath = SafeTempFolderPath();

        // Constructors in the service graph may read paths. Configure them before
        // resolving logging, storage, authentication, themes or window services.
        LogInitializer = Services.GetRequiredService<Is00proLogger>();
        NewThemeService = Services.GetRequiredService<INewThemeService>();
        DatabaseService = Services.GetRequiredService<IDatabaseService>();
        TranslationService = Services.GetRequiredService<ITranslationService>();
        _windowManager = Services.GetRequiredService<Is00proWindowManager>();
        _windowManager.ActiveWindowChanged += WindowManagerActiveWindowChanged;
        UnderlyingThemeService = Services.GetRequiredService<IUnderlyingThemeService>();

        // Keep new contact thumbnails beside the existing avatar cache. The new
        // loader uses distinct file names and leaves legacy cache entries untouched.
        ContactThumbnailLoader.CacheRootFolder = Path.Combine(AppConfiguration.ApplicationDataFolderPath, "thumbnails");

        // ThumbnailService requires ApplicationData paths to be setup, so we initialize it after setting up the paths.
        ThumbnailService = Services.GetRequiredService<IThumbnailService>();

        ConfigureLogging();
    }

    private void CurrentDomain_UnhandledException(object? sender, System.UnhandledExceptionEventArgs e)
        => Log.Fatal(e.ExceptionObject as Exception, "AppDomain Unhandled Exception");

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        => Log.Error(e.Exception, "Unobserved Task Exception");

    private void OnAppUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        Log.Fatal(e.Exception, "Unhandled Exception");
        e.Handled = true;
    }

    public Task InitializeServicesAsync() => Services.GetRequiredService<IApplicationRuntime>().InitializeAsync();

    public bool IsInteractiveLaunchArgs(object args) => args is IActivatedEventArgs;

    public void LogActivation(string log)
        => Log.Information($"{s00proLaunchLogPrefix}{log} (T+{Stopwatch.GetElapsedTime(Program.StartupTimestamp).TotalMilliseconds:F0} ms)");

    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        base.OnLaunched(args);

        LogActivation("OnLaunched.");
    }

    private void ConfigurePrelaunch()
    {
        if (ApiInformation.IsMethodPresent("Windows.ApplicationModel.Core.CoreApplication", "EnablePrelaunch"))
            CoreApplication.EnablePrelaunch(true);
    }

    public abstract IServiceProvider ConfigureServices();

    public void ConfigureLogging()
    {
        string logFilePath = Path.Combine(SafeLocalFolderPath(), Constants.ClientLogFile);
        LogInitializer.SetupLogger(logFilePath);
    }

    public virtual void OnLanguageChanged(AppLanguageModel languageModel)
    {
        if (languageModel == null)
            return;

        var newCulture = new CultureInfo(languageModel.Code);

        ApplicationLanguages.PrimaryLanguageOverride = languageModel.Code;

        CultureInfo.DefaultThreadCurrentCulture = newCulture;
        CultureInfo.DefaultThreadCurrentUICulture = newCulture;

        var flowDirection = newCulture.TextInfo.IsRightToLeft
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight;

        foreach (var window in _windowManager.GetWindows())
        {
            ApplyFlowDirection(window, flowDirection);
        }
    }

    private void WindowManagerActiveWindowChanged(object? sender, WindowEx? window)
    {
        var languageModel = TranslationService.CurrentLanguageModel;
        if (window == null || languageModel == null)
            return;

        var culture = new CultureInfo(languageModel.Code);
        ApplyFlowDirection(window, culture.TextInfo.IsRightToLeft
            ? FlowDirection.RightToLeft
            : FlowDirection.LeftToRight);
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private static void ApplyFlowDirection(WindowEx window, FlowDirection flowDirection)
    {
        void ApplyToRoot()
        {
            if (window.Content is FrameworkElement rootElement)
            {
                rootElement.FlowDirection = flowDirection;
            }
        }

        if (window.DispatcherQueue.HasThreadAccess)
        {
            ApplyToRoot();
        }
        else
        {
            window.DispatcherQueue.TryEnqueue(ApplyToRoot);
        }
    }

    public void Receive(LanguageChanged message) => OnLanguageChanged(TranslationService.CurrentLanguageModel);
}
