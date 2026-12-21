using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.ViewModels.Data;

public class KeyboardShortcutActionViewModel
{
    public s00proApplicationMode Mode { get; }
    public KeyboardShortcutAction Action { get; }

    public string DisplayName => Action switch
    {
        KeyboardShortcutAction.NewMail => Translator.MenuNewMail,
        KeyboardShortcutAction.ToggleReadUnread => Translator.KeyboardShortcuts_ActionToggleReadUnread,
        KeyboardShortcutAction.ToggleFlag => Translator.KeyboardShortcuts_ActionToggleFlag,
        KeyboardShortcutAction.ToggleArchive => Translator.KeyboardShortcuts_ActionToggleArchive,
        KeyboardShortcutAction.Delete => Translator.Buttons_Delete,
        KeyboardShortcutAction.Move => Translator.MailOperation_Move,
        KeyboardShortcutAction.Reply => Translator.MailOperation_Reply,
        KeyboardShortcutAction.ReplyAll => Translator.MailOperation_ReplyAll,
        KeyboardShortcutAction.Forward => Translator.MailOperation_Forward,
        KeyboardShortcutAction.Send => Translator.Buttons_Send,
        KeyboardShortcutAction.NewEvent => Translator.CalendarEventCompose_NewEventButton,
        KeyboardShortcutAction.NewContact => Translator.KeyboardShortcuts_ActionNewContact,
        KeyboardShortcutAction.NewTask => Translator.KeyboardShortcuts_ActionNewTask,
        _ => Action.ToString()
    };

    public KeyboardShortcutActionViewModel(s00proApplicationMode mode, KeyboardShortcutAction action)
    {
        Mode = mode;
        Action = action;
    }

    public override string ToString() => DisplayName;
}
