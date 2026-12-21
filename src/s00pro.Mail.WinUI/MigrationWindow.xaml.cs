using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.WinUI.Helpers;
using s00pro.Mail.WinUI.Interfaces;
using s00pro.Mail.WinUI.Views;
using WinUIEx;

namespace s00pro.Mail.WinUI;

public sealed partial class MigrationWindow : WindowEx, Is00proFrameProvider
{
    private bool _allowClose;
    private bool _isPromptOpen;

    public Frame GetRootFrame() => RootFrame;
    public Frame? GetFrame(NavigationReferenceFrame frameType) =>
        frameType == NavigationReferenceFrame.ShellFrame ? RootFrame : null;

    public MigrationWindow()
    {
        InitializeComponent();
        MinWidth = 760;
        MinHeight = 620;
        Width = 1120;
        Height = 720;
        Title = s00pro.Core.Domain.Translator.MigrationWindow_Title;
        this.SetIcon("Assets/s00pro_Icon.ico");
        this.CenterOnScreen();

        AppWindow.TitleBar.ExtendsContentIntoTitleBar = true;
        AppWindow.Closing += OnAppWindowClosing;
        Closed += OnWindowClosed;
    }

    public void AllowClose() => _allowClose = true;

    private async void OnAppWindowClosing(object sender, AppWindowClosingEventArgs e)
    {
        if (_allowClose || (Application.Current as App)?.IsExiting == true)
            return;

        e.Cancel = true;
        if (_isPromptOpen || RootFrame.Content is not MigrationPage page)
            return;

        _isPromptOpen = true;
        try
        {
            if (await page.ConfirmExitAsync())
                (Application.Current as App)?.ExitApplication();
        }
        finally
        {
            _isPromptOpen = false;
        }
    }

    private void OnWindowClosed(object sender, WindowEventArgs e)
    {
        Closed -= OnWindowClosed;
        AppWindow.Closing -= OnAppWindowClosing;
        WindowCleanupHelper.CleanupFrame(RootFrame);
    }
}
