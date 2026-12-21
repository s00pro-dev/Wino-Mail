using System.Threading;
using System.Threading.Tasks;
using Microsoft.Windows.AppNotifications;
using s00pro.NotificationHost.Contracts;

namespace s00pro.Mail.WinUI.Services;

public interface INotificationHostClient
{
    Task ShowAsync(
        NotificationHostApplication application,
        AppNotification notification,
        CancellationToken cancellationToken = default);

    Task RemoveByTagAsync(
        NotificationHostApplication application,
        string tag,
        CancellationToken cancellationToken = default);
}
