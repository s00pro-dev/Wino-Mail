using s00pro.Core.Domain.Models.Navigation;

namespace s00pro.Core.Domain.Interfaces;

public interface INavigationAware
{
    void OnNavigatedTo(NavigationMode mode, object? parameters);
    void OnNavigatedFrom(NavigationMode mode, object? parameters);
}
