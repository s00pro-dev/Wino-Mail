using s00pro.Core.Domain.Interfaces;

namespace s00pro.Core.ViewModels;

public partial class WelcomeHostPageViewModel : CoreBaseViewModel
{
    public WelcomeHostPageViewModel(INavigationService navigationService)
    {
        NavigationService = navigationService;
    }

    public INavigationService NavigationService { get; }
}
