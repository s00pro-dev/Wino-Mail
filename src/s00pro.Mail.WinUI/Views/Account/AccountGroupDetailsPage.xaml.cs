using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.ViewModels.Data;
using s00pro.Views.Abstract;
using WinRT;

namespace s00pro.Views.Account;

public sealed partial class AccountGroupDetailsPage : AccountGroupDetailsPageAbstract
{
    public AccountGroupDetailsPage()
    {
        InitializeComponent();
    }

    [DynamicWindowsRuntimeCast(typeof(Button))]
    private void AddMember_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { CommandParameter: AccountGroupEntryViewModel entry })
            ViewModel.AddMemberCommand.Execute(entry);
    }

    [DynamicWindowsRuntimeCast(typeof(Button))]
    private void RemoveMember_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { CommandParameter: AccountGroupEntryViewModel entry })
            ViewModel.RemoveMemberCommand.Execute(entry);
    }
}
