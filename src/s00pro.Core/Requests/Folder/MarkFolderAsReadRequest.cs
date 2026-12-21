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

public record MarkFolderAsReadRequest(MailItemFolder Folder, List<MailCopy> MailsToMarkRead) : FolderRequestBase(Folder, FolderSynchronizerOperation.MarkFolderRead), ICustomFolderSynchronizationRequest
{
    public List<Guid> SynchronizationFolderIds => [Folder.Id];

    public bool ExcludeMustHaveFolders => true;

    public override void ApplyUIChanges()
    {
        var updatedMails = MailsToMarkRead?
            .Where(item => item != null && !item.IsRead)
            .Select(item => new MailStateChange(item.UniqueId, IsRead: true))
            .ToList();

        if (updatedMails == null || updatedMails.Count == 0)
            return;

        WeakReferenceMessenger.Default.Send(new BulkMailStateUpdatedMessage(
            updatedMails,
            EntityUpdateSource.ClientUpdated));
    }

    public override void RevertUIChanges()
    {
        var updatedMails = MailsToMarkRead?
            .Where(item => item != null && !item.IsRead)
            .Select(item => new MailStateChange(item.UniqueId, IsRead: false))
            .ToList();

        if (updatedMails == null || updatedMails.Count == 0)
            return;

        WeakReferenceMessenger.Default.Send(new BulkMailStateUpdatedMessage(
            updatedMails,
            EntityUpdateSource.ClientReverted));
    }
}
