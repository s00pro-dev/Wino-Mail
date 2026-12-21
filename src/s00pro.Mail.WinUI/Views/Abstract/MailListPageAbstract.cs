using Microsoft.UI.Xaml.Navigation;
using s00pro.Mail.WinUI;
using s00pro.Mail.ViewModels;

namespace s00pro.Views.Abstract;

public partial class MailListPageAbstract : BasePage<MailListPageViewModel>
{
    protected MailListPageAbstract()
    {
        NavigationCacheMode = NavigationCacheMode.Disabled;
    }
}
