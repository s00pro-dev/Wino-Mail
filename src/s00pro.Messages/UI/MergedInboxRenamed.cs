using System;

namespace s00pro.Messaging.UI;

public record MergedInboxRenamed(Guid MergedInboxId, string NewName) : UIMessageBase<MergedInboxRenamed>;
