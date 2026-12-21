using System.Threading.Tasks;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Navigation;

namespace s00pro.Mail.ViewModels.Messages;

public class ActiveMailFolderChangedEvent : NavigateMailFolderEventArgs
{
    public ActiveMailFolderChangedEvent(IBaseFolderMenuItem baseFolderMenuItem,
                                        TaskCompletionSource<bool> folderInitLoadAwaitTask = null) : base(baseFolderMenuItem, folderInitLoadAwaitTask)
    {
    }
}
