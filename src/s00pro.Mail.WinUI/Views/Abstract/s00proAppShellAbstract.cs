using s00pro.Shell.ViewModels;

namespace s00pro.Mail.WinUI.Views.Abstract;

public abstract class s00proAppShellAbstract : BasePage<s00proAppShellViewModel>
{
    protected s00proAppShellAbstract()
    {
        NavigationCacheMode = Microsoft.UI.Xaml.Navigation.NavigationCacheMode.Disabled;
    }
}
