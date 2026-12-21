using Microsoft.UI.Xaml.Navigation;
using s00pro.Mail.WinUI;
using s00pro.Mail.ViewModels;

namespace s00pro.Views.Abstract;

public abstract class ContactEditPageAbstract : BasePage<ContactEditPageViewModel>
{
    protected ContactEditPageAbstract() => NavigationCacheMode = NavigationCacheMode.Disabled;
}
