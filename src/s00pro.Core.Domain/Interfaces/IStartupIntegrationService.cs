using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

public interface IStartupIntegrationService
{
    Task<StartupBehaviorResult> GetCurrentBehaviorAsync(CancellationToken cancellationToken = default);
    Task<StartupBehaviorResult> SetEnabledAsync(bool isEnabled, CancellationToken cancellationToken = default);
}
