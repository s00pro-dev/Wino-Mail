using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;

namespace s00pro.Core.Requests.Folder;

public record CreateRootFolderRequest(MailItemFolder Folder, string NewFolderName) : FolderRequestBase(Folder, FolderSynchronizerOperation.CreateRootFolder)
{
    public override void ApplyUIChanges() { }
    public override void RevertUIChanges() { }
}
