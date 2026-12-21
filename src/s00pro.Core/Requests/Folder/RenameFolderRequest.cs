using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;
using s00pro.Messaging.UI;

namespace s00pro.Core.Requests.Folder;

public record RenameFolderRequest(MailItemFolder Folder, string CurrentFolderName, string NewFolderName) : FolderRequestBase(Folder, FolderSynchronizerOperation.RenameFolder)
{
    public override void ApplyUIChanges()
    {
        Folder.FolderName = NewFolderName;
        WeakReferenceMessenger.Default.Send(new FolderRenamed(Folder));
    }

    public override void RevertUIChanges()
    {
        Folder.FolderName = CurrentFolderName;
        WeakReferenceMessenger.Default.Send(new FolderRenamed(Folder));
    }
}
