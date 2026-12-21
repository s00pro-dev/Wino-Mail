using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Android.Views.Settings.Accounts;
using s00pro.Mail.ViewModels;

namespace s00pro.Mail.Android.Views.Settings;

/// <summary>
/// Account routes: Manage accounts and its sub-pages (iOS SettingsPageRoutes, the Mac MacPageRegistry.Settings*.cs).
/// Each page activates through its ViewModel's awaitable initialization, as the iOS InitializeAsync overrides do.
/// </summary>
public static partial class SettingsPageRoutes
{
    static partial void RegisterAccountPages(AndroidPageRegistry registry)
    {
        const AndroidPageHost host = AndroidPageHost.Settings;
        registry.Register<ManageAccountsPageFragment, AccountManagementViewModel>(s00proPage.ManageAccountsPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<ManageAccountsPageFragment, AccountManagementViewModel>(s00proPage.AccountManagementPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<AccountDetailsPageFragment, AccountDetailsPageViewModel>(s00proPage.AccountDetailsPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<MergedAccountDetailsPageFragment, MergedAccountDetailsPageViewModel>(s00proPage.MergedAccountDetailsPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<AliasManagementPageFragment, AliasManagementPageViewModel>(s00proPage.AliasManagementPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<MailCategoryManagementPageFragment, MailCategoryManagementPageViewModel>(s00proPage.MailCategoryManagementPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<SignatureManagementPageFragment, SignatureManagementPageViewModel>(s00proPage.SignatureManagementPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter),
            static async vm =>
            {
                vm.OnNavigatedFrom(NavigationMode.New, null);
                await vm.DrainPreferenceWritesAsync();
            });
        registry.Register<FolderCustomizationPageFragment, FolderCustomizationPageViewModel>(s00proPage.FolderCustomizationPage, host,
            static (vm, mode, parameter) => vm.InitializeAsync(mode, parameter));
        registry.Register<MailFiltersPageFragment, MailFiltersPageViewModel>(s00proPage.MailFiltersPage, host, MailFiltersPageFragment.InitializeAsync);
        registry.Register<MailFilterEditorPageFragment, MailFilterEditorPageViewModel>(s00proPage.MailFilterEditorPage, host, MailFilterEditorPageFragment.InitializeAsync);
    }
}
