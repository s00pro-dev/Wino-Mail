using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Platform;

namespace s00pro.Core.Domain.Interfaces;

public interface IClipboardService
{
    Task<PlatformOperationResult> CopyTextAsync(string text, CancellationToken cancellationToken = default);
}
