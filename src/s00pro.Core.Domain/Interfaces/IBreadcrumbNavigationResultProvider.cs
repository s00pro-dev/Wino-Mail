using s00pro.Core.Domain.Models.Navigation;

namespace s00pro.Core.Domain.Interfaces;

public interface IBreadcrumbNavigationResultProvider
{
    NavigationResult? TakeNavigationResult();
}
