using System.Threading;
using System.Threading.Tasks;

namespace s00pro.Core.Domain.Interfaces;

public interface IReaderRuntimeService
{
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);
}
