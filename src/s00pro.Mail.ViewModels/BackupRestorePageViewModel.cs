using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Accounts;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Core.ViewModels;
using s00pro.Messaging.Client.Navigation;
using s00pro.Messaging.UI;

namespace s00pro.Mail.ViewModels;

/// <summary>
/// The single home for backups: a file on this PC, and the encrypted copy in the s00pro Account.
/// This is app-wide data, so it lives under General rather than with a single account.
/// </summary>
public partial class BackupRestorePageViewModel : CoreBaseViewModel
{

    private readonly IMailDialogService _dialogService;

    public BackupRestorePageViewModel(IMailDialogService dialogService)
    {
        _dialogService = dialogService;
    }

    /// <summary>
    /// One flag for both backups: a file transfer and a s00pro Account transfer never run together.
    /// </summary>
    [ObservableProperty]
    public partial bool IsDataTransferInProgress { get; set; }

    /// <summary>
    /// Enables the s00pro Account options. False keeps both cards disabled until the profile is read.
    /// </summary>
    [ObservableProperty]
    public partial bool Iss00proAccountSignedIn { get; set; }



    [RelayCommand]
    private void Opens00proAccountManagement()
        => Messenger.Send(new SettingsRootNavigationRequested(s00proPage.AccountManagementPage));





    private bool CanTransfers00proAccountData() => Iss00proAccountSignedIn && !IsDataTransferInProgress;





    private bool CanTransferLocalData() => !IsDataTransferInProgress;






}
