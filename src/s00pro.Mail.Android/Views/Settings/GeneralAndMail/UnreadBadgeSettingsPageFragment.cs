using System.Globalization;
using Android.Views;
using Android.Widget;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Android.Infrastructure;
using s00pro.Mail.Controls.Android.Settings;
using s00pro.Mail.ViewModels;
using s00pro.Presentation.Android;
using s00pro.Presentation.Bindings;

namespace s00pro.Mail.Android.Views.Settings.GeneralAndMail;

/// <summary>
/// Unread badges: per-account contribution to the combined badge and launch behaviour (Windows UnreadBadgeSettingsPage,
/// iOS UnreadBadgeSettingsPageViewController, same strings). Each account card keeps its switch trailing; the unread
/// count and Configure sit under the text on phone width.
/// </summary>
public sealed class UnreadBadgeSettingsPageFragment : SettingsPageFragment<UnreadBadgeSettingsPageViewModel>
{
    private s00proSettingsGroup? _accounts;
    private BindingScope? _rowScope;

    protected override void BuildPage()
    {
        var vm = VM;
        _accounts = Add(new s00proSettingsGroup(Ctx, Translator.UnreadBadges_Accounts_Title, Translator.UnreadBadges_Accounts_Description));
        Bindings.Own(new ActionDisposable(() => _rowScope?.Dispose()));
        Bind.Collection(vm.Accounts, RebuildAccounts);

        // Opening the counted folder at launch needs a taskbar or Dock badge (not mobile).
        if (!vm.IsLaunchNavigationAvailable) return;

        AddGroup(Translator.UnreadBadges_LaunchBehaviour_Title,
            Card(Translator.UnreadBadges_Launch_Title, Translator.UnreadBadges_Launch_Description, s00proIconGlyph.Open,
                Bind.Switch(vm, nameof(vm.IsLaunchNavigationEnabled), s => s.IsLaunchNavigationEnabled, (s, v) => s.IsLaunchNavigationEnabled = v, Translator.UnreadBadges_Launch_Title)));
    }

    private void RebuildAccounts()
    {
        if (_accounts is not { } accounts) return;
        _rowScope?.Dispose();
        _rowScope = new BindingScope();
        var rows = Bind.Child(_rowScope);
        accounts.Clear();
        foreach (var account in VM.Accounts.ToList())
        {
            var description = string.IsNullOrWhiteSpace(account.CountSourceDescription)
                ? account.DescriptionText
                : $"{account.DescriptionText}\n{account.CountSourceDescription}";
            var card = new s00proSettingsCard(Ctx, account.AccountName ?? string.Empty, description, s00proIconGlyph.Person,
                rows.Switch(account, nameof(account.ContributesToTaskbar), a => a.ContributesToTaskbar, (a, v) => a.ContributesToTaskbar = v, Translator.UnreadBadges_Account_Contribute));

            var count = Text(string.Format(CultureInfo.CurrentCulture, Translator.UnreadBadges_Account_UnreadFormat, account.UnreadCount), s00proTextStyle.BodyStrong);
            count.SetTextColor(s00proColors.SecondaryText(Ctx));
            var configure = rows.Button(Translator.UnreadBadges_Account_Configure, VM.ConfigureAccountCommand, () => account);
            var footer = new LinearLayout(Ctx) { Orientation = Orientation.Horizontal };
            footer.SetGravity(GravityFlags.CenterVertical);
            footer.AddView(count, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
            footer.AddView(configure, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent));
            footer.LayoutParameters = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            card.BottomContent = footer;
            accounts.Add(card);
        }
        accounts.Visibility = accounts.RowCount == 0 ? ViewStates.Gone : ViewStates.Visible;
    }
}
