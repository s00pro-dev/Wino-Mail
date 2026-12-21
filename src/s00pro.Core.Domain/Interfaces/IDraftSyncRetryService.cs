using System;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Core.Domain.Interfaces;

public interface IDraftSyncRetryService
{
    Task<bool> QueueEligibleRetriesAsync(Guid accountId, Is00proSynchronizerBase synchronizer);

    Task RetryNowAsync(MailCopy draftCopy);
}
