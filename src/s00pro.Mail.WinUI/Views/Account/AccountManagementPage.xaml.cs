using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using s00pro.Core.ViewModels.Data;
using s00pro.Mail.ViewModels.Data;
using s00pro.Views.Abstract;

namespace s00pro.Views;

public sealed partial class AccountManagementPage : AccountManagementPageAbstract
{
    public AccountManagementPage()
    {
        InitializeComponent();
    }

    protected override void ReleasePageResources()
        => ReleaseTemplateSelector("AccountProviderViewModelTemplateSelector");

    private void EditMergedAccounts_Click(object sender, RoutedEventArgs e)
    {
        if (sender is SettingsCard card && card.CommandParameter is MergedAccountProviderDetailViewModel mergedAccount)
        {
            ViewModel.EditMergedAccountsCommand.Execute(mergedAccount);
        }
    }

    private void RootAccountTemplate_Click(object sender, RoutedEventArgs e)
    {
        if (sender is SettingsCard card && card.CommandParameter is AccountProviderDetailViewModel accountDetails)
        {
            ViewModel.NavigateAccountDetailsCommand.Execute(accountDetails);
        }
    }

}
