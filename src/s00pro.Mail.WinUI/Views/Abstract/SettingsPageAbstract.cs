using Microsoft.UI.Xaml.Navigation;
using s00pro.Mail.WinUI;
using s00pro.Core.ViewModels;

namespace s00pro.Views.Abstract;

public abstract class SettingsPageAbstract : BasePage<SettingsPageViewModel>
{
    protected SettingsPageAbstract()
    {
        NavigationCacheMode = NavigationCacheMode.Disabled;
    }
}
