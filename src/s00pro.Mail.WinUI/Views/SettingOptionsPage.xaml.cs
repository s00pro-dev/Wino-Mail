using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Settings;
using s00pro.Core.ViewModels.Data;
using s00pro.Mail.ViewModels.Data;
using s00pro.Views.Abstract;
using WinRT;

namespace s00pro.Views.Settings;

public sealed partial class SettingOptionsPage : SettingOptionsPageAbstract
{
    public SettingOptionsPage()
    {
        InitializeComponent();
    }

    protected override void ReleasePageResources()
        => ReleaseTemplateSelector("AccountProviderViewModelTemplateSelector");

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private void SettingOptionClicked(object sender, RoutedEventArgs e)
    {
        s00proPage? page = sender switch
        {
            FrameworkElement element when element.Tag is s00proPage p => p,
            _ => null
        };

        if (page.HasValue)
        {
            ViewModel.NavigateSubDetailCommand.Execute(page.Value);
        }
    }

    private void AccountSettingClicked(object sender, RoutedEventArgs e)
    {
        if (sender is SettingsCard settingsCard && settingsCard.CommandParameter is AccountProviderDetailViewModel account)
        {
            ViewModel.NavigateToAccount(account);
        }
    }

    private void MergedAccountSettingClicked(object sender, RoutedEventArgs e)
    {
        if (sender is SettingsCard settingsCard && settingsCard.CommandParameter is MergedAccountProviderDetailViewModel account)
        {
            ViewModel.NavigateToAccount(account);
        }
    }

    private void AddAccountSettingClicked(object sender, RoutedEventArgs e)
    {
        ViewModel.NavigateToAddAccount();
    }

    private void ManageAccountsClicked(object sender, RoutedEventArgs e)
    {
        ViewModel.NavigateToManageAccounts();
    }

    private void SettingsSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput || string.IsNullOrWhiteSpace(sender.Text))
        {
            ViewModel.UpdateSearchSuggestions(sender.Text);
        }
    }

    private void SettingsSearchSuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (args.SelectedItem is SettingsNavigationItemInfo selectedSetting)
        {
            ViewModel.SearchQuery = selectedSetting.Title;
        }
    }

    private void SettingsSearchQuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        var selectedSetting = args.ChosenSuggestion as SettingsNavigationItemInfo
                              ?? ViewModel.GetBestSearchSuggestion(args.QueryText);

        ViewModel.NavigateToSetting(selectedSetting);
    }

    public override void OnLanguageChanged()
    {
        base.OnLanguageChanged();

        // This will make sure Translator bindings are updated.
        Bindings.Update();
    }
}
