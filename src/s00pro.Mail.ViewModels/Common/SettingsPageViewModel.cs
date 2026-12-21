using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Settings;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Mail.ViewModels.Data;

namespace s00pro.Core.ViewModels;

public partial class SettingsPageViewModel : CoreBaseViewModel, IShellMenuOwner
{
    private readonly IAccountService _accountService;
    private IReadOnlyList<SettingsNavigationItemInfo> _accountSearchItems = [];
    private bool _isAccountSearchIndexInitialized;
    private int _activePageGeneration;

    private readonly SettingsMenuProvider _settingsMenuProvider;

    public SettingsPageViewModel(
        INavigationService navigationService,
        IStatePersistanceService statePersistenceService,
        IAccountService accountService,
        SettingsMenuProvider settingsMenuProvider)
    {
        NavigationService = navigationService;
        StatePersistenceService = statePersistenceService;
        _accountService = accountService;
        ShellMenuProvider = settingsMenuProvider;
        _settingsMenuProvider = settingsMenuProvider;
    }

    /// <summary>
    /// The settings pane belongs to the settings mode provider; the page just hands it to
    /// the shell when it is navigated to.
    /// </summary>
    public IShellMenuProvider ShellMenuProvider { get; }

    public INavigationService NavigationService { get; }
    public IStatePersistanceService StatePersistenceService { get; }

    [ObservableProperty]
    public partial string CurrentDescription { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ManageAccountsDescription { get; set; } = string.Empty;

    public async Task UpdateActivePageAsync(s00proPage pageType, object parameter = null, string pageTitle = null)
    {
        var generation = Interlocked.Increment(ref _activePageGeneration);
        await RefreshAccountSummaryAsync();

        // Navigations that follow each other quickly can finish out of order; only the latest page sets the description.
        var description = await GetPageDescriptionAsync(pageType, parameter, pageTitle).ConfigureAwait(false);
        await ExecuteUIThread(() =>
        {
            if (generation == Volatile.Read(ref _activePageGeneration))
                CurrentDescription = description;
        });
    }

    public async Task<IReadOnlyList<SettingsNavigationItemInfo>> SearchSettingsAsync(string query)
    {
        if (!_isAccountSearchIndexInitialized)
            await RefreshAccountSummaryAsync().ConfigureAwait(false);

        var results = SettingsNavigationInfoProvider.Search(query, ManageAccountsDescription, _accountSearchItems)
            .Where(item => item.PageType is not { } page || _settingsMenuProvider.IsPageAvailable(page))
            .ToArray();
        return results
            .Where(item => item.PageType is not { } page || page != s00proPage.s00proIntelligenceManagementPage && page != s00proPage.IntelligenceCoveragePage)
            .ToArray();
    }

    private IEnumerable<SettingsNavigationItemInfo> CreateAccountSearchItems(MailAccount account)
    {
        var accountTitle = !string.IsNullOrWhiteSpace(account.Address)
            ? string.Format(Translator.SettingsAccountDetails_NavigationTitle, account.Address)
            : account.Name ?? Translator.AccountDetailsPage_Title;
        var accountSearchText = string.Join(' ', new[] { account.Name, account.Address }.Where(value => !string.IsNullOrWhiteSpace(value)));

        yield return CreateAccountSearchItem(
            account,
            accountTitle,
            Translator.SettingsAccountDetails_Subtitle,
            s00proPage.AccountDetailsPage,
            AccountDetailsTab.General,
            accountSearchText,
            includeDestination: false);

        if (account.IsContactAccessGranted)
        {
            yield return CreateAccountSearchItem(
                account,
                Translator.AccountDetailsPage_PeopleSourceTitle,
                Translator.AccountDetailsPage_PeopleSourceDescription,
                s00proPage.AccountDetailsPage,
                AccountDetailsTab.People,
                "contacts people address book source",
                includeDestination: false);
        }

        if (account.IsTaskAccessGranted)
        {
            yield return CreateAccountSearchItem(
                account,
                Translator.AccountDetailsPage_TasksSourceTitle,
                Translator.AccountDetailsPage_TasksSourceDescription,
                s00proPage.AccountDetailsPage,
                AccountDetailsTab.ToDo,
                "tasks to do list source",
                includeDestination: false);
        }

        if (!account.IsMailAccessGranted)
            yield break;

        yield return CreateAccountSearchItem(
            account,
            Translator.MailFilters_Title,
            Translator.MailFilters_Description,
            s00proPage.MailFiltersPage,
            AccountDetailsTab.Mail,
            "rules filters automation");
        yield return CreateAccountSearchItem(
            account,
            Translator.SettingsSignature_Title,
            Translator.SettingsSignature_Description,
            s00proPage.SignatureManagementPage,
            AccountDetailsTab.Mail,
            "signature");
        yield return CreateAccountSearchItem(
            account,
            Translator.FolderCustomization_Title,
            Translator.FolderCustomization_Description,
            s00proPage.FolderCustomizationPage,
            AccountDetailsTab.Mail,
            "folders folder list");

        if (account.IsAliasSyncSupported)
        {
            yield return CreateAccountSearchItem(
                account,
                Translator.SettingsManageAliases_Title,
                Translator.SettingsManageAliases_Description,
                s00proPage.AliasManagementPage,
                AccountDetailsTab.Mail,
                "aliases sender addresses");
        }

        if (account.IsCategorySyncSupported)
        {
            yield return CreateAccountSearchItem(
                account,
                Translator.MailCategoryManagementPage_Title,
                Translator.MailCategoryManagementPage_Description,
                s00proPage.MailCategoryManagementPage,
                AccountDetailsTab.Mail,
                "categories labels");
        }

        if (account.ProviderType is MailProviderType.IMAP4 or MailProviderType.POP3)
        {
            yield return CreateAccountSearchItem(
                account,
                Translator.ImapCalDavSettingsPage_TitleEdit,
                Translator.ImapCalDavSettingsPage_Subtitle,
                s00proPage.ImapCalDavSettingsPage,
                AccountDetailsTab.General,
                "incoming SMTP mail server connection");
        }
    }

    private static SettingsNavigationItemInfo CreateAccountSearchItem(
        MailAccount account,
        string title,
        string description,
        s00proPage destinationPage,
        AccountDetailsTab accountTab,
        string searchKeywords,
        bool includeDestination = true)
    {
        var accountTitle = !string.IsNullOrWhiteSpace(account.Address)
            ? string.Format(Translator.SettingsAccountDetails_NavigationTitle, account.Address)
            : account.Name ?? Translator.AccountDetailsPage_Title;
        var routeSteps = new List<SettingsNavigationRouteStep>
        {
            new(Translator.SettingsManageAccountSettings_Title, s00proPage.ManageAccountsPage),
            new(accountTitle, s00proPage.AccountDetailsPage, new AccountDetailsNavigationContext(account.Id, accountTab))
        };

        if (includeDestination)
            routeSteps.Add(new SettingsNavigationRouteStep(title, destinationPage, account.Id));

        var accountName = !string.IsNullOrWhiteSpace(account.Name) ? account.Name : account.Address;
        var contextualDescription = string.Format(Translator.SettingsAccountSubpage_Subtitle, title, accountName);

        return new SettingsNavigationItemInfo(
            destinationPage,
            title,
            contextualDescription,
            searchKeywords: $"{searchKeywords} {description} {account.Name} {account.Address}",
            navigationRoute: new SettingsNavigationRoute(routeSteps));
    }

    private async Task RefreshAccountSummaryAsync()
    {
        var accounts = await _accountService.GetAccountsAsync().ConfigureAwait(false);
        var count = accounts?.Count ?? 0;
        var accountSearchItems = (accounts ?? []).SelectMany(CreateAccountSearchItems).ToArray();

        await ExecuteUIThread(() =>
        {
            ManageAccountsDescription = string.Format(Translator.SettingsOptions_AccountsSummary, count);
            _accountSearchItems = accountSearchItems;
            _isAccountSearchIndexInitialized = true;
        });
    }

    private async Task<string> GetPageDescriptionAsync(s00proPage pageType, object parameter, string pageTitle)
    {
        switch (pageType)
        {
            case s00proPage.AccountDetailsPage:
                var accountName = await GetAccountNameAsync(parameter).ConfigureAwait(false);
                return string.Format(Translator.SettingsAccountDetails_Subtitle, accountName ?? pageTitle ?? Translator.AccountDetailsPage_Title);
            case s00proPage.MergedAccountDetailsPage:
                return parameter is AccountGroupDetailsNavigationContext { GroupId: null }
                    ? Translator.AccountGroupDetailsPage_NewDescription
                    : Translator.SettingsEditLinkedInbox_Description;
            case s00proPage.AliasManagementPage:
                return Translator.SettingsManageAliases_Description;
            case s00proPage.FolderCustomizationPage:
                return Translator.FolderCustomization_Description;
            case s00proPage.MailCategoryManagementPage:
                return Translator.MailCategoryManagementPage_Description;
            case s00proPage.MailFiltersPage:
            case s00proPage.MailFilterEditorPage:
                return Translator.MailFilters_Description;
            case s00proPage.SignatureManagementPage:
                return Translator.SettingsSignature_Description;
            case s00proPage.ImapCalDavSettingsPage:
                return Translator.ImapCalDavSettingsPage_Subtitle;
            case s00proPage.s00proIntelligenceManagementPage:
                return Translator.SemanticIndex_PageDescription;
            case s00proPage.IntelligenceCoveragePage:
                return Translator.SemanticIndex_CoverageEditorPageDescription;
            case s00proPage.s00proIntelligencePage:
                return Translator.s00proIntelligence_SettingsDescription;
            case s00proPage.VoiceControlSettingsPage:
                return Translator.VoiceControlSettings_Description;
            case s00proPage.VoiceBrainPage:
                return Translator.VoiceBrain_Description;
            case s00proPage.MailClassificationPage:
                return Translator.s00proIntelligence_MailClassification_PageDescription;
            case s00proPage.ProviderSelectionPage:
            case s00proPage.SpecialImapCredentialsPage:
            case s00proPage.AccountSetupProgressPage:
                return Translator.SettingsHome_ManageAccounts_Description;
            case s00proPage.CreateEmailTemplatePage:
                return Translator.SettingsEmailTemplates_NewTemplateDescription;
            case s00proPage.ReaderActionsPage:
                return Translator.ReaderActions_Description;
            case s00proPage.CalendarAccountSettingsPage:
                var calendarAccountName = await GetCalendarAccountNameAsync(parameter).ConfigureAwait(false);
                return string.Format(
                    Translator.CalendarAccountSettings_Description,
                    calendarAccountName ?? pageTitle ?? Translator.CalendarSettings_Preferences_Title);
        }

        var rootPage = SettingsNavigationInfoProvider.GetRootPage(pageType);

        if (rootPage == s00proPage.ManageAccountsPage && parameter is Guid)
        {
            var accountName = await GetAccountNameAsync(parameter).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(accountName))
            {
                return string.Format(
                    Translator.SettingsAccountSubpage_Subtitle,
                    pageTitle ?? SettingsNavigationInfoProvider.GetPageTitle(pageType),
                    accountName);
            }
        }

        return SettingsNavigationInfoProvider.GetInfo(rootPage, ManageAccountsDescription).Description;
    }

    private async Task<string> GetAccountNameAsync(object parameter)
    {
        var accountId = parameter switch
        {
            Guid id => id,
            AccountDetailsNavigationContext context => context.AccountId,
            _ => Guid.Empty
        };

        if (accountId == Guid.Empty)
            return null;

        var account = await _accountService.GetAccountAsync(accountId).ConfigureAwait(false);
        return account?.Name;
    }

    private Task<string> GetCalendarAccountNameAsync(object parameter)
        => GetAccountNameAsync(parameter is AccountCalendar calendar ? calendar.AccountId : parameter);
}
