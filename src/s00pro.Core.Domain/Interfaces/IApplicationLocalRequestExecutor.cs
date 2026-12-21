using System.Threading.Tasks;

namespace s00pro.Core.Domain.Interfaces;

public interface IApplicationLocalRequestExecutor
{
    Task ExecuteAsync(IRequestBase request);
}
