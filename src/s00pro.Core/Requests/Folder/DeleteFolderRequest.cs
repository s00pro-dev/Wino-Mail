using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;
using s00pro.Messaging.UI;

namespace s00pro.Core.Requests.Folder;

public record DeleteFolderRequest(MailItemFolder Folder) : FolderRequestBase(Folder, FolderSynchronizerOperation.DeleteFolder)
{
    public override void ApplyUIChanges()
    {
        WeakReferenceMessenger.Default.Send(new FolderDeleted(Folder));
    }

    public override void RevertUIChanges() { }
}
