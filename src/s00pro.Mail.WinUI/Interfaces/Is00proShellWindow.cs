using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace s00pro.Mail.WinUI.Interfaces;

public interface Is00proShellWindow
{
    void HandleAppActivation(string? launchArguments, string? tileId = null, string? appId = null);
    TitleBar GetTitleBar();
    Frame GetMainFrame();
    FrameworkElement GetRootContent();
}
