using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

public interface IAccountCreationDialog
{
    Task ShowDialogAsync(CancellationTokenSource cancellationTokenSource);
    void Complete(bool cancel);
    AccountCreationDialogState State { get; set; }
}
