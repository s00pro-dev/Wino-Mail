using System;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Models.MailItem;

namespace s00pro.Core.Domain.Interfaces;

public interface IDraftUpdateCoordinator : IAsyncDisposable
{
    void Schedule(DraftUpdateSnapshot snapshot);
    Task<MailCopy> StopAsync(Guid accountId, Guid uniqueId);
    Task StopAccountAsync(Guid accountId);
}
