using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Requests;
using s00pro.Messaging.UI;

namespace s00pro.Core.Requests.Folder;

public record EmptyFolderRequest(MailItemFolder Folder, List<MailCopy> MailsToDelete) : FolderRequestBase(Folder, FolderSynchronizerOperation.EmptyFolder), ICustomFolderSynchronizationRequest
{
    public bool ExcludeMustHaveFolders => false;
    public override void ApplyUIChanges()
    {
        var removedMails = MailsToDelete?
            .Where(item => item != null)
            .ToList();

        if (removedMails == null || removedMails.Count == 0)
            return;

        WeakReferenceMessenger.Default.Send(new BulkMailRemovedMessage(removedMails, EntityUpdateSource.ClientUpdated));
    }

    public override void RevertUIChanges()
    {
        var addedMails = MailsToDelete?
            .Where(item => item != null)
            .ToList();

        if (addedMails == null || addedMails.Count == 0)
            return;

        WeakReferenceMessenger.Default.Send(new BulkMailAddedMessage(addedMails, EntityUpdateSource.ClientReverted));
    }

    public List<Guid> SynchronizationFolderIds => [Folder.Id];
}
