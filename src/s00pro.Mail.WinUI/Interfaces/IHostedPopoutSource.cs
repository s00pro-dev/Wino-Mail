using Microsoft.UI.Xaml;
using s00pro.Mail.WinUI;
using s00pro.Mail.WinUI.Models;

namespace s00pro.Mail.WinUI.Interfaces;

public interface IHostedPopoutSource
{
    bool CanPopOutCurrentContent();
    FrameworkElement? GetCurrentHostedContent();
    HostedPopoutDescriptor CreatePopoutDescriptor(IPopoutClient client);
    FrameworkElement DetachHostedContent();
    void OnHostedContentPoppedOut(FrameworkElement content, HostedContentPopoutWindow window, HostedPopoutDescriptor descriptor);
    void OnHostedPopoutClosed(FrameworkElement content, HostedPopoutDescriptor descriptor);
}
