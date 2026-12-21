using System.Threading.Tasks;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Navigation;

namespace s00pro.Messaging.Client.Mails;

/// <summary>
/// Selects the given FolderMenuItem in the shell folders list.
/// </summary>
public class NavigateMailFolderEvent : NavigateMailFolderEventArgs
{
    public NavigateMailFolderEvent(IBaseFolderMenuItem baseFolderMenuItem, TaskCompletionSource<bool> folderInitLoadAwaitTask = null)
        : base(baseFolderMenuItem, folderInitLoadAwaitTask)
    {
    }
}
