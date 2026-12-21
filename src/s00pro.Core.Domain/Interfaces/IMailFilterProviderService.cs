using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Interfaces;

public interface IMailFilterProviderService
{
    bool SupportsProviderFilters(MailAccount account);
    Task<bool> IsProviderFiltersEnabledAsync(Guid accountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MailFilter>> GetFiltersAsync(MailAccount account, CancellationToken cancellationToken = default);
    Task<MailFilter> CreateFilterAsync(MailAccount account, MailFilter filter, CancellationToken cancellationToken = default);
    Task UpdateFilterAsync(MailAccount account, MailFilter filter, CancellationToken cancellationToken = default);
    Task DeleteFilterAsync(MailAccount account, MailFilter filter, CancellationToken cancellationToken = default);
}
