using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Migration;

namespace s00pro.Core.Domain.Interfaces;

public interface IAuthenticationTokenMigrationService
{
    Task<AuthenticationTokenMigrationResult> PrepareAsync(
        IReadOnlyCollection<MigrationAccountOptions> accounts,
        CancellationToken cancellationToken = default);

    Task FinalizeAsync(
        IReadOnlyCollection<MigrationAccountOptions> accounts,
        CancellationToken cancellationToken = default);
}

public sealed record AuthenticationTokenMigrationResult(
    bool OutlookCacheMigrated,
    IReadOnlyCollection<Guid> ReusableGmailAccountIds);
