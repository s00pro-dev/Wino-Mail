using System;
using System.Threading.Tasks;

namespace s00pro.Core.Domain.Interfaces;

public interface ISynchronizerFactory
{
    Task<Is00proSynchronizerBase> GetAccountSynchronizerAsync(Guid accountId);
    Task InitializeAsync();
    Task DeleteSynchronizerAsync(Guid accountId);
}
