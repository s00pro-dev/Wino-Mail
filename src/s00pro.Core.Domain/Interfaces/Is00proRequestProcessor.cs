using System.Collections.Generic;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Core.Domain.Models.Contacts;
using s00pro.Core.Domain.Models.MailItem;
using s00pro.Core.Domain.Models.Tasks;

namespace s00pro.Core.Domain.Interfaces;

public interface Is00proRequestProcessor
{
    /// <summary>
    /// Prepares proper folder action requests for synchronizers to execute.
    /// </summary>
    /// <param name="request"></param>
    /// <returns>Base request that synchronizer can execute.</returns>
    Task<IFolderActionRequest> PrepareFolderRequestAsync(FolderOperationPreperationRequest request);

    /// <summary>
    /// Prepares proper s00pro requests for synchronizers to execute categorized by AccountId and FolderId.
    /// </summary>
    /// <param name="operation">User action</param>
    /// <param name="mailCopyIds">Selected mails.</param>
    /// <exception cref="UnavailableSpecialFolderException">When required folder target is not available for account.</exception>
    /// <returns>Base request that synchronizer can execute.</returns>
    Task<List<IMailActionRequest>> PrepareRequestsAsync(MailOperationPreperationRequest request);

    /// <summary>
    /// Validates and snapshots a contact mutation without changing persistent state.
    /// </summary>
    Task<IContactActionRequest> PrepareContactRequestAsync(ContactOperationPreparationRequest request);

    /// <summary>
    /// Validates and snapshots a task mutation without changing persistent state.
    /// </summary>
    Task<ITaskActionRequest> PrepareTaskRequestAsync(TaskOperationPreparationRequest request);
}
