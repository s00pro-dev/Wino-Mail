using s00pro.Core.Domain.Models.Folders;

namespace s00pro.Messaging.UI;

public record FolderSynchronizationEnabled(IMailItemFolder MailItemFolder) : UIMessageBase<FolderSynchronizationEnabled>;
