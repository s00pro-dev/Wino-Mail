using Android.Views;
using s00pro.Presentation.Android;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.ViewModels;

namespace s00pro.Mail.Android.Views.Settings.GeneralAndMail;

/// <summary>
/// Message list: sender pictures, swipe actions, threads and the remaining row options (Windows MessageListPage, iOS
/// MessageListPageViewController, same card order). The phone list has one row density and no pointer, so density and hover
/// actions are unavailable (SettingAvailability: MailListDensity, HoverActions). A settings page is a list of titles (owner, 15 Oct 2026), so the
/// Windows live preview row, which is not a setting, is not shown.
/// </summary>
public sealed class MessageListPageFragment : SettingsPageFragment<MessageListPageViewModel>
{
    protected override void BuildPage()
    {
        var vm = VM;
        var p = vm.PreferencesService;

        // Sender pictures
        var clearCache = Card(string.Empty, null, s00proIconGlyph.None, Bind.Button(Translator.SettingsMailList_ClearAvatarsCache_Button, vm.ClearAvatarsCacheCommand));
        var senderPictures = Expander(Translator.SettingsShowSenderPictures_Title, Translator.SettingsShowSenderPictures_Description, s00proIconGlyph.Person,
            Bind.Switch(p, nameof(p.IsShowSenderPicturesEnabled), s => s.IsShowSenderPicturesEnabled, (s, v) => s.IsShowSenderPicturesEnabled = v, Translator.SettingsShowSenderPictures_Title),
            clearCache);

        AddGroup(null, senderPictures);

        // Swipe actions
        static bool SwipeOn(IPreferencesService s) => s.IsSwipeActionsEnabled;
        AddGroup(null, Expander(Translator.SettingsSwipeActions_Title, Translator.SettingsSwipeActions_Description, s00proIconGlyph.ArrowSwap,
            Bind.Switch(p, nameof(p.IsSwipeActionsEnabled), s => s.IsSwipeActionsEnabled, (s, v) => s.IsSwipeActionsEnabled = v, Translator.SettingsSwipeActions_Title),
            CustomisedAccountsNote(vm),
            Bind.Enabled(SwipeScopeCard(vm), p, nameof(p.IsSwipeActionsEnabled), SwipeOn),
            Bind.Enabled(StackedCard(Translator.SettingsSwipeActionLeft, null, s00proIconGlyph.None,
                Bind.PopUp(vm, vm.AvailableSwipeActionsTranslations, nameof(vm.LeftSwipeActionIndex), s => s.LeftSwipeActionIndex, (s, v) => s.LeftSwipeActionIndex = v)),
                p, nameof(p.IsSwipeActionsEnabled), SwipeOn),
            Bind.Enabled(StackedCard(Translator.SettingsSwipeActionRight, null, s00proIconGlyph.None,
                Bind.PopUp(vm, vm.AvailableSwipeActionsTranslations, nameof(vm.RightSwipeActionIndex), s => s.RightSwipeActionIndex, (s, v) => s.RightSwipeActionIndex = v)),
                p, nameof(p.IsSwipeActionsEnabled), SwipeOn)));

        AddGroup(null,
            Card(Translator.SettingsMailListActionBar_Title, Translator.SettingsMailListActionBar_Description, s00proIconGlyph.Window,
                Bind.Switch(p, nameof(p.IsMailListActionBarEnabled), s => s.IsMailListActionBarEnabled, (s, v) => s.IsMailListActionBarEnabled = v, Translator.SettingsMailListActionBar_Title)),
            StackedCard(Translator.SettingsShowAccountNickname_Title, Translator.SettingsShowAccountNickname_Description, s00proIconGlyph.PersonTag,
                Bind.PopUp(vm, vm.AccountNicknamePositionOptions, nameof(vm.SelectedAccountNicknamePositionIndex), s => s.SelectedAccountNicknamePositionIndex, (s, v) => s.SelectedAccountNicknamePositionIndex = v)),
            Card(Translator.SettingsMailListGroupHeaders_Title, Translator.SettingsMailListGroupHeaders_Description, s00proIconGlyph.GroupList,
                Bind.Switch(p, nameof(p.IsMailListGroupHeadersEnabled), s => s.IsMailListGroupHeadersEnabled, (s, v) => s.IsMailListGroupHeadersEnabled = v, Translator.SettingsMailListGroupHeaders_Title)),
            Bind.Enabled(StackedCard(Translator.SettingsMailListDateGroupingType_Title, Translator.SettingsMailListDateGroupingType_Description, s00proIconGlyph.CalendarWeek,
                Bind.PopUp(vm, vm.DateGroupingTypeOptions, nameof(vm.SelectedDateGroupingTypeIndex), s => s.SelectedDateGroupingTypeIndex, (s, v) => s.SelectedDateGroupingTypeIndex = v)),
                p, nameof(p.IsMailListGroupHeadersEnabled), s => s.IsMailListGroupHeadersEnabled),
            StackedCard(Translator.SettingsTimeFormat_Title, Translator.SettingsTimeFormat_Description, s00proIconGlyph.Clock,
                Bind.PopUp(vm, vm.TimeFormatPreferenceOptions, nameof(vm.SelectedTimeFormatPreferenceIndex), s => s.SelectedTimeFormatPreferenceIndex, (s, v) => s.SelectedTimeFormatPreferenceIndex = v)),
            Card(Translator.SettingsOtherInboxUnreadNotice_Title, Translator.SettingsOtherInboxUnreadNotice_Description, s00proIconGlyph.Mail,
                Bind.Switch(p, nameof(p.IsOtherInboxUnreadNoticeEnabled), s => s.IsOtherInboxUnreadNoticeEnabled, (s, v) => s.IsOtherInboxUnreadNoticeEnabled = v, Translator.SettingsOtherInboxUnreadNotice_Title)),
            Card(Translator.SettingsMarkAsReadOnMoveToTrash_Title, Translator.SettingsMarkAsReadOnMoveToTrash_Description, s00proIconGlyph.Delete,
                Bind.Switch(p, nameof(p.IsMarkAsReadOnMoveToTrashEnabled), s => s.IsMarkAsReadOnMoveToTrashEnabled, (s, v) => s.IsMarkAsReadOnMoveToTrashEnabled = v, Translator.SettingsMarkAsReadOnMoveToTrash_Title)));

        // Threads
        AddGroup(null, Expander(Translator.SettingsThreads_Title, Translator.SettingsThreads_Description, s00proIconGlyph.TextBulletListTree, null,
            Card(Translator.SettingsThreads_Enabled_Title, Translator.SettingsThreads_Enabled_Description, s00proIconGlyph.None,
                Bind.Switch(p, nameof(p.IsThreadingEnabled), s => s.IsThreadingEnabled, (s, v) => s.IsThreadingEnabled = v, Translator.SettingsThreads_Enabled_Title)),
            Bind.Enabled(StackedCard(Translator.SettingsThreadOrder_Title, Translator.SettingsThreadOrder_Description, s00proIconGlyph.None,
                Bind.PopUp(vm, vm.ThreadItemSortingOptions, nameof(vm.SelectedThreadItemSortingIndex), s => s.SelectedThreadItemSortingIndex, (s, v) => s.SelectedThreadItemSortingIndex = v)),
                p, nameof(p.IsThreadingEnabled), s => s.IsThreadingEnabled)));

        AddGroup(null,
            Card(Translator.SettingsShowPreviewText_Title, Translator.SettingsShowPreviewText_Description, s00proIconGlyph.TextDescription,
                Bind.Switch(p, nameof(p.IsShowPreviewEnabled), s => s.IsShowPreviewEnabled, (s, v) => s.IsShowPreviewEnabled = v, Translator.SettingsShowPreviewText_Title)));
    }

    /// <summary>
    /// "All accounts" or one account whose swipe actions the pickers below edit, with "Use all accounts" while that
    /// account carries its own (Windows MessageListPage scope card). Hidden with a single account and no override.
    /// </summary>
    private View SwipeScopeCard(MessageListPageViewModel vm)
    {
        var popup = Bind.PopUp<MessageListPageViewModel, string>(vm, s => s.ActionScopeOptions, option => option, nameof(vm.SelectedSwipeScopeIndex),
            s => s.SelectedSwipeScopeIndex >= 0 && s.SelectedSwipeScopeIndex < s.ActionScopeOptions.Count ? s.ActionScopeOptions[s.SelectedSwipeScopeIndex] : null,
            (s, option) => { var index = s.ActionScopeOptions.IndexOf(option); if (index >= 0) s.SelectedSwipeScopeIndex = index; },
            itemsProperty: nameof(vm.ActionScopeOptions));
        var useDefaults = Bind.Button(Translator.SettingsActionScope_UseAllAccounts, vm.UseDefaultSwipeActionsCommand);
        Bind.Visible(useDefaults, vm, nameof(vm.CanUseDefaultSwipeActions), s => s.CanUseDefaultSwipeActions);
        var card = StackedCard(Translator.SettingsActionScope_Title, vm.SwipeScopeDescription, s00proIconGlyph.None, Row(popup, useDefaults));
        Bind.Bind(vm, nameof(vm.SwipeScopeDescription), s => s.SwipeScopeDescription, description => card.Description = description);
        Bind.Visible(card, vm, nameof(vm.IsAccountScopeAvailable), s => s.IsAccountScopeAvailable);
        return card;
    }

    /// <summary>The accounts that carry their own swipe actions, shown while any does.</summary>
    private View CustomisedAccountsNote(MessageListPageViewModel vm)
    {
        var note = Bind.Label(vm, nameof(vm.CustomisedSwipeAccountsText), s => s.CustomisedSwipeAccountsText, s00proTextStyle.Description, 0);
        var card = Card(string.Empty, null, s00proIconGlyph.None, note);
        Bind.Visible(card, vm, nameof(vm.HasCustomisedSwipeAccounts), s => s.HasCustomisedSwipeAccounts);
        return card;
    }
}
