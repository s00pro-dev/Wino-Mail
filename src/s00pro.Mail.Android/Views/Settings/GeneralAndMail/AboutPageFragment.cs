using Android.Graphics.Drawables;
using Android.Views;
using Android.Widget;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.ViewModels;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Controls.Android.Settings;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Views.Settings.GeneralAndMail;

/// <summary>
/// About: app identity, links, diagnostics and version (Windows AboutPage, iOS AboutPageViewController, same card order).
/// The Microsoft Store link follows the ViewModel's store availability, which is false on Android.
/// </summary>
public sealed class AboutPageFragment : SettingsPageFragment<AboutPageViewModel>
{
    protected override void BuildPage()
    {
        var vm = VM;
        var p = vm.PreferencesService;

        var appIcon = new ImageView(Ctx);
        appIcon.SetImageDrawable(AppIcon());
        appIcon.Visibility = appIcon.Drawable is null ? ViewStates.Gone : ViewStates.Visible;
        appIcon.ImportantForAccessibility = ImportantForAccessibility.No;
        var name = Text("s00pro Mail", s00proTextStyle.Title);
        var description = Text(Translator.SettingsAbouts00pro_AppDescription, s00proTextStyle.Description);
        var version = Text(Translator.SettingsAboutVersion + vm.VersionName, s00proTextStyle.Description);
        var texts = Stack(Resource.Dimension.s00pro_space_3xs, name, description, version);
        var hero = new LinearLayout(Ctx) { Orientation = Orientation.Horizontal };
        hero.SetGravity(GravityFlags.CenterVertical);
        int iconSize = s00proTokens.Px(Ctx, Resource.Dimension.s00pro_mail_about_icon);
        hero.AddView(appIcon, new LinearLayout.LayoutParams(iconSize, iconSize));
        hero.AddView(texts, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1) { MarginStart = s00proTokens.Px(Ctx, Resource.Dimension.s00pro_space_l) });
        Add(hero);

        AddGroup(null,
            CommandCard(Translator.SettingsWhatsNew_Title, Translator.SettingsWhatsNew_Description, s00proIconGlyph.Announcement, vm.OpenWhatsNewCommand));

        var links = Group(null,
            Link(Translator.SettingsWebsite_Title, Translator.SettingsWebsite_Description, s00proIconGlyph.Globe, () => vm.WebsiteUrl),
            Link(Translator.SettingsAboutGithub_Title, Translator.SettingsAboutGithub_Description, s00proIconGlyph.GitHub, () => vm.GitHubUrl),
            Link(Translator.SettingsDiscord_Title, Translator.SettingsDiscord_Description, s00proIconGlyph.Discord, () => vm.DiscordChannelUrl));
        if (vm.IsMicrosoftStoreAvailable)
            links.Add(Link(Translator.SettingsStore_Title, Translator.SettingsStore_Description, s00proIconGlyph.MicrosoftStore, () => "Store"));
        links.Add(Link(Translator.SettingsPaypal_Title, Translator.SettingsPaypal_Description, s00proIconGlyph.PayPal, () => vm.PaypalUrl));
        links.Add(Link(Translator.SettingsPrivacyPolicy_Title, Translator.SettingsPrivacyPolicy_Description, s00proIconGlyph.Eye, () => vm.PrivacyPolicyUrl));
        Add(links);

        // Logging is turned on and off in Privacy & security; About keeps sharing and uploading the log.
        var logsCard = Card(Translator.PrivacySecurity_AboutLogs_Title, Translator.PrivacySecurity_AboutLogs_Description, s00proIconGlyph.None,
            Row(Bind.Button(Translator.Buttons_Share, vm.Shares00proLogCommand),
                Bind.Button(Translator.Buttons_UploadLogs, vm.Uploads00proLogsCommand)));

        var copy = Bind.IconButton(s00proIconGlyph.Copy, Translator.SettingsDiagnostics_DiagnosticId_Title);
        Bind.Views.Command(copy, vm.CopyDiagnosticIdCommand);
        var diagnosticCard = Card(Translator.SettingsDiagnostics_DiagnosticId_Title, Translator.SettingsDiagnostics_DiagnosticId_Description, s00proIconGlyph.None, copy);
        var identifier = Bind.Label(p, nameof(p.DiagnosticId), s => s.DiagnosticId, maximumLines: 0);
        identifier.SetTextIsSelectable(true);
        diagnosticCard.BottomContent = identifier;

        AddGroup(null, Expander(Translator.SettingsDiagnostics_Title, Translator.SettingsDiagnostics_Description, s00proIconGlyph.Bug, null,
            logsCard, diagnosticCard));
    }

    private s00proSettingsCard Link(string header, string description, s00proIconGlyph icon, Func<string> url)
    {
        var card = CommandCard(header, description, icon, VM.NavigateCommand, () => url());
        card.SetActionIcon(s00proIconGlyph.Open);
        return card;
    }

    /// <summary>The launcher icon of the installed package, or null.</summary>
    private Drawable? AppIcon()
    {
        try
        {
            return Ctx.ApplicationInfo is { } info ? Ctx.PackageManager?.GetApplicationIcon(info) : null;
        }
        catch (Exception exception)
        {
            ReportError(exception);
            return null;
        }
    }
}
