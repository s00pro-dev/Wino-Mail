using Microsoft.Extensions.DependencyInjection;
using s00pro.Mail.WinUI;
using s00pro.Mail.WinUI.Services;
using s00pro.Views.Abstract;

namespace s00pro.Views.Settings;

public sealed partial class AppPreferencesPage : AppPreferencesPageAbstract
{
    /// <summary>Windows-only shell preferences (the taskbar identity per app mode).</summary>
    public WindowsShellPreferences ShellPreferences { get; } = s00proApplication.Current.Services.GetRequiredService<WindowsShellPreferences>();

    public AppPreferencesPage()
    {
        this.InitializeComponent();
    }

    public override void OnLanguageChanged()
    {
        base.OnLanguageChanged();

        Bindings.Update();
    }
}
