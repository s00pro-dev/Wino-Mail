using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Serilog;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Models.Accounts;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.CardDav;
using s00pro.Core.Domain.Models.Connectivity;
using s00pro.Mail.ViewModels.Helpers;
using s00pro.Core.Domain.Exceptions;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Calendar;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Core.Domain.Models.Synchronization;
using s00pro.Core.Services;
using s00pro.Core.ViewModels;
using s00pro.Core.ViewModels.Data;
using s00pro.Mail.ViewModels.Data;
using s00pro.Messaging.Client.Navigation;
using s00pro.Messaging.UI;

namespace s00pro.Mail.ViewModels;

public partial class AccountManagementViewModel : AccountManagementPageViewModelBase,
    IRecipient<AccountLayoutChanged>
{

    private readonly Is00proLogger _s00proLogger;
    private readonly ISpecialImapProviderConfigResolver _specialImapProviderConfigResolver;
    private readonly ICalDavClient _calDavClient;

    public IMailDialogService MailDialogService { get; }

    public AccountManagementViewModel(IMailDialogService dialogService,
                                      INavigationService navigationService,
                                      IAccountService accountService,
                                      IKnownImapProviderCatalog providerCatalog,
                                      Is00proLogger s00proLogger,
                                      ISpecialImapProviderConfigResolver specialImapProviderConfigResolver,
                                      ICalDavClient calDavClient,
                                      IAuthenticationProvider authenticationProvider,
                                      IPreferencesService preferencesService,
                                      IPlatformCapabilities platformCapabilities) : base(dialogService, navigationService, accountService, providerCatalog, authenticationProvider, preferencesService)
    {
        MailDialogService = dialogService;
        _s00proLogger = s00proLogger;
        _specialImapProviderConfigResolver = specialImapProviderConfigResolver;
        _calDavClient = calDavClient;
    }

    [ObservableProperty]
    public partial bool IsDataTransferInProgress { get; set; }

    [RelayCommand]
    private async Task CreateMergedAccountAsync()
    {
        var linkName = await DialogService.ShowTextInputDialogAsync(string.Empty, Translator.DialogMessage_CreateLinkedAccountTitle, Translator.DialogMessage_CreateLinkedAccountMessage, Translator.Buttons_Create);

        if (string.IsNullOrEmpty(linkName)) return;

        // Create arbitary empty merged inbox with an empty Guid and go to edit page.
        var mergedInbox = new MergedInbox()
        {
            Id = Guid.Empty,
            Name = linkName
        };

        var mergedAccountProviderDetailViewModel = new MergedAccountProviderDetailViewModel(mergedInbox, new List<AccountProviderDetailViewModel>());

        Messenger.Send(new BreadcrumbNavigationRequested(mergedAccountProviderDetailViewModel.MergedInbox.Name,
                                 s00proPage.MergedAccountDetailsPage,
                                 mergedAccountProviderDetailViewModel));
    }

    [RelayCommand]
    private void CreateAccountGroup()
        => Messenger.Send(new BreadcrumbNavigationRequested(Translator.AccountGroupDetailsPage_NewTitle,
                                                           s00proPage.MergedAccountDetailsPage,
                                                           new AccountGroupDetailsNavigationContext(null)));

    public async void Receive(AccountLayoutChanged message) => await InitializeAccountsAsync();

    protected override void RegisterRecipients()
    {
        base.RegisterRecipients();

        Messenger.Register<AccountLayoutChanged>(this);
    }

    protected override void UnregisterRecipients()
    {
        base.UnregisterRecipients();

        Messenger.Unregister<AccountLayoutChanged>(this);
    }

    [RelayCommand]
    private async Task AddNewAccountAsync()
    {
        Messenger.Send(new BreadcrumbNavigationRequested(
            Translator.WelcomeWizard_Step2Title,
            s00proPage.ProviderSelectionPage,
            ProviderSelectionNavigationContext.CreateForSettingsAddAccount()));
    }

    public Task StartAddNewAccountAsync() => AddNewAccountAsync();

    private async Task ValidateSpecialImapConnectivityAsync(CustomServerInformation serverInformation)
    {
        while (true)
        {
            var connectivityResult = await SynchronizationManager.Instance
                .TestImapConnectivityAsync(serverInformation)
                .ConfigureAwait(false);

            if (!connectivityResult.IsCertificateUIRequired)
            {
                if (!connectivityResult.IsSuccess)
                    throw new InvalidOperationException(connectivityResult.FailedReason ?? Translator.IMAPSetupDialog_ConnectionFailedMessage);
                break;
            }

            await ServerCertificateTrustFlow.AcceptAsync(
                connectivityResult.CertificateFailure,
                connectivityResult.FailedReason,
                serverInformation,
                serverInformation.AccountId,
                ShowCertificatePromptAsync).ConfigureAwait(false);
        }

        if (serverInformation.CalendarSupportMode != ImapCalendarSupportMode.CalDav)
            return;

        if (string.IsNullOrWhiteSpace(serverInformation.CalDavServiceUrl))
            throw new InvalidOperationException(Translator.ImapCalDavSettingsPage_CalDavUrlRequired);

        while (true)
        {
            var settings = new CalDavConnectionSettings
            {
                ServiceUri = new Uri(serverInformation.CalDavServiceUrl, UriKind.Absolute),
                Username = serverInformation.CalDavUsername,
                Password = serverInformation.CalDavPassword,
                EndpointTrust = DavEndpointTrust.For(serverInformation, MailServerProtocol.CalDav)
            };

            try
            {
                await _calDavClient.DiscoverCalendarsAsync(settings).ConfigureAwait(false);
                return;
            }
            catch (Exception ex) when (ServerCertificateTrustFlow.TryGetFailure(ex, out var failure))
            {
                await ServerCertificateTrustFlow.AcceptAsync(
                    failure,
                    null,
                    serverInformation,
                    serverInformation.AccountId,
                    ShowCertificatePromptAsync).ConfigureAwait(false);
            }
        }
    }

    private Task<bool> ShowCertificatePromptAsync(ServerCertificateTrustPrompt prompt)
        => ExecuteUIThreadAsync(() => MailDialogService.ShowServerCertificateTrustDialogAsync(prompt));

    [RelayCommand]
    private void EditMergedAccounts(MergedAccountProviderDetailViewModel mergedAccountProviderDetailViewModel)
    {
        Messenger.Send(new BreadcrumbNavigationRequested(mergedAccountProviderDetailViewModel.MergedInbox.Name,
                                             s00proPage.MergedAccountDetailsPage,
                                             mergedAccountProviderDetailViewModel));
    }

    [RelayCommand(CanExecute = nameof(CanReorderAccounts))]
    private Task ReorderAccountsAsync() => MailDialogService.ShowAccountReorderDialogAsync(availableAccounts: Accounts);





    private bool CanTransferLocalData() => !IsDataTransferInProgress;

    public override void OnNavigatedFrom(NavigationMode mode, object? parameters)
    {
        base.OnNavigatedFrom(mode, parameters);

        Accounts.CollectionChanged -= AccountCollectionChanged;

        PropertyChanged -= PagePropertyChanged;
    }

    private void AccountCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
    {
        ReorderAccountsCommand.NotifyCanExecuteChanged();
    }

    private void PagePropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StartupAccount) && StartupAccount != null)
        {
            PreferencesService.StartupEntityId = StartupAccount.StartupEntityId;
        }
    }

    public override async void OnNavigatedTo(NavigationMode mode, object? parameters)
        => await InitializeAsync(mode, parameters);

    public async Task InitializeAsync(NavigationMode mode, object? parameters)
    {
        base.OnNavigatedTo(mode, parameters);

        Accounts.CollectionChanged -= AccountCollectionChanged;
        Accounts.CollectionChanged += AccountCollectionChanged;

        await InitializeAccountsAsync();

        // Returning here from the account must not forward into it again.
        if (mode != NavigationMode.Back && parameters is AccountDetailsNavigationContext accountDetailsContext)
        {
            NavigateToRequestedAccountDetails(accountDetailsContext);
        }

        PropertyChanged -= PagePropertyChanged;
        PropertyChanged += PagePropertyChanged;
    }

    public override async Task InitializeAccountsAsync()
    {
        await ExecuteUIThread(() =>
        {
            StartupAccount = null;
            Accounts.Clear();
        }).ConfigureAwait(false);

        var accounts = await AccountService.GetAccountsAsync().ConfigureAwait(false);

        // Group accounts and display merged ones at the top.
        var groupedAccounts = accounts.GroupBy(a => a.MergedInboxId);

        await ExecuteUIThread(() =>
        {
            foreach (var accountGroup in groupedAccounts)
            {
                var mergedInboxId = accountGroup.Key;

                if (mergedInboxId == null)
                {
                    foreach (var account in accountGroup)
                    {
                        var accountDetails = GetAccountProviderDetails(account);

                        Accounts.Add(accountDetails);
                    }
                }
                else
                {
                    var mergedInbox = accountGroup.First(a => a.MergedInboxId == mergedInboxId).MergedInbox;

                    var holdingAccountProviderDetails = accountGroup.Select(a => GetAccountProviderDetails(a)).ToList();
                    var mergedAccountViewModel = new MergedAccountProviderDetailViewModel(mergedInbox, holdingAccountProviderDetails);

                    Accounts.Add(mergedAccountViewModel);
                }
            }

            // Handle startup entity.
            if (PreferencesService.StartupEntityId != null)
            {
                StartupAccount = Accounts.FirstOrDefault(a => a.StartupEntityId == PreferencesService.StartupEntityId);
            }
        });
    }




}
