#if DEBUG
using Android.App;
using Android.OS;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Personalization;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.ViewModels.Navigation;

namespace s00pro.Mail.Android.Views.Settings;

/// <summary>
/// Debug-only Settings commands for emulator checks (the iOS SettingsDebug twin), for example
/// <c>adb shell am start -n com.s00promail.android/com.s00promail.android.SettingsDebug --es command page --es arg MessageListPage</c>.
/// Commands: <c>settings</c> (open the root list), <c>page X</c> (open the Settings page <see cref="s00proPage"/> X),
/// <c>accountpage X</c> (an account sub-page for the first account), <c>close</c>, <c>theme Name</c> (select a predefined theme), <c>mode light|dark|system</c>, <c>accent #RRGGBB</c> and
/// <c>dialog X</c> (<see cref="SettingsDebugDialogs"/>; opened without awaiting, cancel it on screen). Results go to the log.
/// </summary>
[Activity(Name = "com.s00promail.android.SettingsDebug", Exported = true, NoHistory = true, Theme = "@android:style/Theme.Translucent.NoTitleBar")]
public sealed class SettingsDebugActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        var command = Intent?.GetStringExtra("command") ?? string.Empty;
        var argument = Intent?.GetStringExtra("arg") ?? string.Empty;
        Finish();
        _ = RunAsync(command, argument);
    }

    private static async Task RunAsync(string command, string argument)
    {
        try
        {
            if (MainApplication.Services is not { } services) return;
            var navigation = services.GetRequiredService<AndroidNavigationService>();
            var host = (INavigationHost)navigation;
            var theme = services.GetRequiredService<INewThemeService>();
            switch (command)
            {
                case "settings":
                    await host.ShowSettingsAsync(null, null);
                    break;
                case "page" when Enum.TryParse<s00proPage>(argument, out var page):
                    await host.ShowSettingsAsync(null, null);
                    await navigation.SelectSettingsRootPageAsync(page);
                    break;
                case "accountpage" when Enum.TryParse<s00proPage>(argument, out var accountPage):
                    // Account details first, then the sub-page with the first account's id (what AccountDetails sends).
                    var account = (await services.GetRequiredService<IAccountService>().GetAccountsAsync()).FirstOrDefault();
                    if (account is null) break;
                    await host.ShowSettingsAsync(null, null);
                    await navigation.SelectSettingsRootPageAsync(s00proPage.AccountDetailsPage, account.Id);
                    await host.ShowSettingsAsync(accountPage, account.Id);
                    break;
                case "close":
                    await host.CloseSettingsAsync();
                    break;
                case "theme":
                    var match = s00proThemeCatalog.PredefinedThemes.FirstOrDefault(item => string.Equals(item.Name, argument, StringComparison.OrdinalIgnoreCase));
                    if (match is not null) await theme.SelectThemeAsync(match.Id);
                    break;
                case "mode":
                    theme.RootTheme = argument switch
                    {
                        "light" => ApplicationElementTheme.Light,
                        "dark" => ApplicationElementTheme.Dark,
                        _ => ApplicationElementTheme.Default
                    };
                    break;
                case "accent":
                    theme.AccentColor = argument;
                    break;
                case "dialog":
                    SettingsDebugDialogs.Open(services, argument);
                    break;
                default:
                    Serilog.Log.Warning("Unknown settings debug command {Command}.", command);
                    break;
            }
            Serilog.Log.Information("Settings debug command {Command} {Argument} done.", command, argument);
        }
        catch (Exception exception) { Serilog.Log.Error(exception, "Settings debug command {Command} failed.", command); }
    }
}
#endif
