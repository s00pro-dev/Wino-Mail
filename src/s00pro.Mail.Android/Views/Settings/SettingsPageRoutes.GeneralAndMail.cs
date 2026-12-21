using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Core.ViewModels;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Android.Views.Settings.GeneralAndMail;
using s00pro.Mail.ViewModels;

namespace s00pro.Mail.Android.Views.Settings;

public static partial class SettingsPageRoutes
{
    /// <summary>
    /// General and Mail pages (iOS SettingsPageRoutes, same order). Activation mirrors each iOS controller's
    /// InitializeAsync / DeactivateAsync override; pages without one keep OnNavigatedTo / OnNavigatedFrom.
    /// </summary>
    static partial void RegisterGeneralAndMailPages(AndroidPageRegistry registry)
    {
        const AndroidPageHost host = AndroidPageHost.Settings;

        // OnNavigatedTo / OnNavigatedFrom; the fragment owns the 30 s snooze refresh while its view exists.
        registry.Register<NotificationSettingsPageFragment, NotificationSettingsPageViewModel>(s00proPage.NotificationSettingsPage, host);
        registry.Register<AboutPageFragment, AboutPageViewModel>(s00proPage.AboutPage, host);
        registry.Register<MailPreferencesPageFragment, MailPreferencesPageViewModel>(s00proPage.MailPreferencesPage, host,
            static (vm, mode, parameter) => vm.InitializeNavigationAsync(mode, parameter));
        registry.Register<MessageListPageFragment, MessageListPageViewModel>(s00proPage.MessageListPage, host,
            static (vm, mode, parameter) => vm.InitializeNavigationAsync(mode, parameter));
        registry.Register<UnreadBadgeSettingsPageFragment, UnreadBadgeSettingsPageViewModel>(s00proPage.UnreadBadgeSettingsPage, host);
        registry.Register<AccountUnreadBadgePageFragment, AccountUnreadBadgePageViewModel>(s00proPage.AccountUnreadBadgePage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter),
            static async vm =>
            {
                vm.OnNavigatedFrom(NavigationMode.New, null);
                await vm.DrainPreferenceWritesAsync();
            });
        registry.Register<PrivacySecurityPageFragment, PrivacySecurityPageViewModel>(s00proPage.PrivacySecurityPage, host);
        registry.Register<RemoteContentRulesPageFragment, RemoteContentRulesPageViewModel>(s00proPage.RemoteContentRulesPage, host);
        registry.Register<ReadComposePanePageFragment, ReadComposePanePageViewModel>(s00proPage.ReadComposePanePage, host);
        registry.Register<ReaderActionsPageFragment, ReaderActionsPageViewModel>(s00proPage.ReaderActionsPage, host);
        // iOS InitializeAsync: OnNavigatedTo, then the load the page waits for (the fragment reads the result from the entry).
        registry.Register<EmailTemplatesPageFragment, EmailTemplatesPageViewModel>(s00proPage.EmailTemplatesPage, host,
            activated: EmailTemplatesPageFragment.LoadAsync);
        registry.Register<CreateEmailTemplatePageFragment, CreateEmailTemplatePageViewModel>(s00proPage.CreateEmailTemplatePage, host,
            activated: CreateEmailTemplatePageFragment.LoadAsync);
        registry.Register<StoragePageFragment, StoragePageViewModel>(s00proPage.StoragePage, host,
            static (vm, mode, parameter) => vm.InitializeNavigationAsync(mode, parameter));
    }
}
