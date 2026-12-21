using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Migration;

namespace s00pro.Core.Domain.Interfaces;

public interface IMigrationAccountAuthorizationService
{
    Task AuthenticateAsync(
        MigrationAccountOptions options,
        CancellationToken cancellationToken = default);

    Task SkipAsync(
        MigrationAccountOptions options,
        CancellationToken cancellationToken = default);
}
