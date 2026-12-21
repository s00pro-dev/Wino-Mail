using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Mail.ViewModels;

namespace s00pro.Mail.Android.Views.Settings.GeneralAndMail;

/// <summary>
/// Mail preferences: startup mailbox, sync interval, search mode, undo, mark as read and mail behaviour (Windows
/// MailPreferencesPage, iOS MailPreferencesPageViewController). Dropdowns and steppers sit under the card text on a phone.
/// </summary>
public sealed class MailPreferencesPageFragment : SettingsPageFragment<MailPreferencesPageViewModel>
{
    protected override void BuildPage()
    {
        var vm = VM;
        var p = vm.PreferencesService;

        var startup = Bind.PopUp<MailPreferencesPageViewModel, IAccountProviderDetailViewModel>(vm,
            s => s.StartupAccounts.ToList(), item => item.StartupEntityTitle,
            nameof(vm.StartupAccount), s => s.StartupAccount, (s, v) => s.StartupAccount = v,
            itemsCollection: vm.StartupAccounts);

        AddGroup(null,
            StackedCard(Translator.SettingsStartupItem_Title, Translator.SettingsStartupItem_Description, s00proIconGlyph.Home, startup),
            vm.IsSyncIntervalAvailable ? StackedCard(Translator.SettingsAppPreferences_EmailSyncInterval_Title, Translator.SettingsAppPreferences_EmailSyncInterval_Description, s00proIconGlyph.Sync,
                Bind.Stepper(vm, nameof(vm.EmailSyncIntervalMinutes), s => s.EmailSyncIntervalMinutes, (s, v) => s.EmailSyncIntervalMinutes = v, 1, 1440,
                    accessibilityLabel: Translator.SettingsAppPreferences_EmailSyncInterval_Title)) : null,
            StackedCard(Translator.SettingsAppPreferences_SearchMode_Title, Translator.SettingsAppPreferences_SearchMode_Description, s00proIconGlyph.Find,
                Bind.PopUp<MailPreferencesPageViewModel, string>(vm, s => s.SearchModes, item => item,
                    nameof(vm.SelectedDefaultSearchMode), s => s.SelectedDefaultSearchMode, (s, v) => s.SelectedDefaultSearchMode = v)));

        // Undo: the switch stays trailing; its interval stepper sits under the text.
        var undoSend = Card(Translator.SettingsAppPreferences_UndoSendingDrafts_Title, Translator.SettingsAppPreferences_UndoSendingDrafts_Description, s00proIconGlyph.Send,
            Bind.Switch(p, nameof(p.IsUndoSendingDraftsEnabled), s => s.IsUndoSendingDraftsEnabled, (s, v) => s.IsUndoSendingDraftsEnabled = v, Translator.SettingsAppPreferences_UndoSendingDrafts_Title));
        undoSend.BottomContent = Bind.Enabled(
            Bind.Stepper(vm, nameof(vm.UndoSendingDraftsIntervalInSeconds), s => s.UndoSendingDraftsIntervalInSeconds, (s, v) => s.UndoSendingDraftsIntervalInSeconds = v, 1, 10,
                accessibilityLabel: Translator.SettingsAppPreferences_UndoSendingDrafts_Title),
            p, nameof(p.IsUndoSendingDraftsEnabled), s => s.IsUndoSendingDraftsEnabled);

        var undoDelete = Card(Translator.SettingsAppPreferences_UndoDeletingMails_Title, Translator.SettingsAppPreferences_UndoDeletingMails_Description, s00proIconGlyph.Delete,
            Bind.Switch(p, nameof(p.IsUndoDeletingMailsEnabled), s => s.IsUndoDeletingMailsEnabled, (s, v) => s.IsUndoDeletingMailsEnabled = v, Translator.SettingsAppPreferences_UndoDeletingMails_Title));
        undoDelete.BottomContent = Bind.Enabled(
            Bind.Stepper(vm, nameof(vm.UndoDeletingMailsIntervalInSeconds), s => s.UndoDeletingMailsIntervalInSeconds, (s, v) => s.UndoDeletingMailsIntervalInSeconds = v, 1, 10,
                accessibilityLabel: Translator.SettingsAppPreferences_UndoDeletingMails_Title),
            p, nameof(p.IsUndoDeletingMailsEnabled), s => s.IsUndoDeletingMailsEnabled);

        // Mark as read: the Windows radio buttons become a dropdown; the delay applies to the timer option.
        var markOptions = new[] { Translator.SettingsMarkAsRead_WhenSelected, Translator.SettingsMarkAsRead_DontChange, Translator.SettingsMarkAsRead_Timer };
        var delay = Bind.Stepper(vm, nameof(vm.MarkAsDelay), s => s.MarkAsDelay, (s, v) => s.MarkAsDelay = v, 0, 120,
            accessibilityLabel: Translator.SettingsMarkAsRead_SecondsToWait);

        AddGroup(null,
            Expander(Translator.SettingsAppPreferences_UndoActions_Title, Translator.SettingsAppPreferences_UndoActions_Description, s00proIconGlyph.ArrowUndo, null,
                undoSend,
                undoDelete),
            Expander(Translator.SettingsMarkAsRead_Title, Translator.SettingsMarkAsRead_Description, s00proIconGlyph.MarkRead, null,
                StackedCard(Translator.SettingsMarkAsRead_Title, null, s00proIconGlyph.None,
                    Bind.PopUp(vm, markOptions, nameof(vm.SelectedMarkAsOptionIndex), s => s.SelectedMarkAsOptionIndex, (s, v) => s.SelectedMarkAsOptionIndex = v)),
                Bind.Enabled(StackedCard(Translator.SettingsMarkAsRead_SecondsToWait, null, s00proIconGlyph.None, delay),
                    vm, nameof(vm.SelectedMarkAsOptionIndex), s => s.SelectedMarkAsOptionIndex == 2)));

        AddGroup(null,
            Card(Translator.SettingsAutoSelectNextItem_Title, Translator.SettingsAutoSelectNextItem_Description, s00proIconGlyph.List,
                Bind.Switch(p, nameof(p.AutoSelectNextItem), s => s.AutoSelectNextItem, (s, v) => s.AutoSelectNextItem = v, Translator.SettingsAutoSelectNextItem_Title)),
            Card(Translator.SettingsDeleteProtection_Title, Translator.SettingsDeleteProtection_Description, s00proIconGlyph.ShieldError,
                Bind.Switch(p, nameof(p.IsHardDeleteProtectionEnabled), s => s.IsHardDeleteProtectionEnabled, (s, v) => s.IsHardDeleteProtectionEnabled = v, Translator.SettingsDeleteProtection_Title)),
            Card(Translator.SettingsEmptyJunkFolderCommand_Title, Translator.SettingsEmptyJunkFolderCommand_Description, s00proIconGlyph.Delete,
                Bind.Switch(p, nameof(p.IsShowEmptyJunkFolderEnabled), s => s.IsShowEmptyJunkFolderEnabled, (s, v) => s.IsShowEmptyJunkFolderEnabled = v, Translator.SettingsEmptyJunkFolderCommand_Title)));
    }
}
