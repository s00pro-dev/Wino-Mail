using s00pro.Core.Domain.Models.Synchronization;

namespace s00pro.Messaging.UI;

public enum UndoableMailActionPackState
{
    Queued,
    Undone,
    Expired
}

public record UndoableMailActionPackChanged(
    UndoableMailActionPack Pack,
    UndoableMailActionPackState State) : UIMessageBase<UndoableMailActionPackChanged>;
