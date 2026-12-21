using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Synchronization;

namespace s00pro.Core.Domain.Interfaces;

public interface ISynchronizerErrorHandlerFactory
{
    Task<bool> HandleErrorAsync(SynchronizerErrorContext error);
}
