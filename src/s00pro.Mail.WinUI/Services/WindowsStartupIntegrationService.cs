using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Services;

namespace s00pro.Mail.WinUI.Services;

public sealed class WindowsStartupIntegrationService(NativeAppService nativeService) : IStartupIntegrationService
{
    public Task<StartupBehaviorResult> GetCurrentBehaviorAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return nativeService.GetCurrentStartupBehaviorAsync();
    }

    public Task<StartupBehaviorResult> SetEnabledAsync(bool isEnabled, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return nativeService.ToggleStartupBehavior(isEnabled);
    }
}
