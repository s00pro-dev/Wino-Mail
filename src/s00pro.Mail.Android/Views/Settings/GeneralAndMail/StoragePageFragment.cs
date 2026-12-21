using Android.Views;
using Android.Widget;
using Microsoft.Extensions.DependencyInjection;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.Controls.Android.Common;
using s00pro.Mail.Controls.Android.Settings;
using s00pro.Mail.ViewModels;
using s00pro.Mail.ViewModels.Data;
using s00pro.Presentation.Android;
using s00pro.Presentation.Bindings;

namespace s00pro.Mail.Android.Views.Settings.GeneralAndMail;

/// <summary>
/// Storage: the local MIME cache summary with a scan button, then one expander per account (account icon, name, usage)
/// with "delete all" and "delete older than" actions (Windows StoragePage, iOS StoragePageViewController).
/// </summary>
public sealed class StoragePageFragment : SettingsPageFragment<StoragePageViewModel>
{
    private s00proSettingsGroup? _accounts;
    private BindingScope? _rowScope;

    protected override void BuildPage()
    {
        var vm = VM;
        var summary = Bind.Label(vm, nameof(vm.SummaryText), s => s.SummaryText, maximumLines: 0);
        var scan = Bind.Button(Translator.SettingsStorage_ScanFolder, vm.RefreshStorageCommand, primary: true);
        Bind.Enabled(scan, vm, nameof(vm.IsBusy), s => !s.IsBusy);
        var hero = Card(Translator.SettingsStorage_Title, Translator.SettingsStorage_Description, s00proIconGlyph.Storage, scan);
        hero.BottomContent = summary;
        AddGroup(null, hero);

        _accounts = Add(new s00proSettingsGroup(Ctx));
        Bindings.Own(new s00pro.Mail.Android.Infrastructure.ActionDisposable(() => _rowScope?.Dispose()));
        Bind.Collection(vm.AccountStorageItems, RebuildAccounts);
    }

    private void RebuildAccounts()
    {
        if (_accounts is not { } accounts) return;
        _rowScope?.Dispose();
        _rowScope = new BindingScope();
        var rows = Bind.Child(_rowScope);
        accounts.Clear();
        var pictures = MainApplication.Services?.GetService<IPictureStorageService>();

        foreach (var item in VM.AccountStorageItems.ToList())
        {
            var expander = new s00proSettingsExpander(Ctx, item.AccountName, item.SizeDescription);
            var icon = new s00proAccountIconView(Ctx) { Size = s00proTokens.Dp(Ctx, Resource.Dimension.s00pro_mail_account_icon), DisplayName = item.AccountName };
            if (pictures is not null) icon.Account = MailAccountIconInfoFactory.Create(item.Account, pictures);
            expander.HeaderCard.LeadingView = icon;
            rows.Bind(item, nameof(item.SizeDescription), i => i.SizeDescription, text => expander.HeaderCard.Description = text);

            var deleteAll = rows.Button(Translator.SettingsStorage_DeleteAll_Button, item.DeleteAllCommand, () => item);
            expander.Add(rows.Enabled(new s00proSettingsCard(Ctx, Translator.SettingsStorage_DeleteAll_Title, Translator.SettingsStorage_DeleteAll_Description, s00proIconGlyph.None, deleteAll),
                item, nameof(item.IsBusy), i => !i.IsBusy));

            // Four period buttons do not fit beside the text on a phone: a 2×2 grid under it.
            var older = Stack(Resource.Dimension.s00pro_space_s,
                EqualRow(rows.Button(Translator.SettingsStorage_DeleteOld_1Month, item.DeleteOneMonthCommand, () => item),
                         rows.Button(Translator.SettingsStorage_DeleteOld_3Months, item.DeleteThreeMonthsCommand, () => item)),
                EqualRow(rows.Button(Translator.SettingsStorage_DeleteOld_6Months, item.DeleteSixMonthsCommand, () => item),
                         rows.Button(Translator.SettingsStorage_DeleteOld_1Year, item.DeleteYearCommand, () => item)));
            var olderCard = new s00proSettingsCard(Ctx, Translator.SettingsStorage_DeleteOld_Title, Translator.SettingsStorage_DeleteOld_Description);
            older.LayoutParameters = new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, ViewGroup.LayoutParams.WrapContent);
            olderCard.BottomContent = older;
            expander.Add(rows.Enabled(olderCard, item, nameof(item.IsBusy), i => !i.IsBusy));
            accounts.Add(expander);
        }
        accounts.Visibility = accounts.RowCount == 0 ? ViewStates.Gone : ViewStates.Visible;
    }

    private LinearLayout EqualRow(View first, View second)
    {
        var row = new LinearLayout(Ctx) { Orientation = Orientation.Horizontal };
        row.AddView(first, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
        row.AddView(second, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1) { MarginStart = s00proTokens.Px(Ctx, Resource.Dimension.s00pro_space_s) });
        return row;
    }
}
