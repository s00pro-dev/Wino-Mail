using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Activation;

internal static class AppModeActivationResolver
{
    public static s00proApplicationMode Resolve(string? launchArguments, string? tileId, string? appId, s00proApplicationMode defaultMode = s00proApplicationMode.Mail)
        => s00pro.Core.Activation.AppModeActivationResolver.Resolve(launchArguments, tileId, appId, defaultMode);

    public static bool TryResolveExplicit(string? launchArguments, string? tileId, string? appId, out s00proApplicationMode mode)
    {
        var mailDefaultMode = Resolve(launchArguments, tileId, appId, s00proApplicationMode.Mail);
        var calendarDefaultMode = Resolve(launchArguments, tileId, appId, s00proApplicationMode.Calendar);
        var contactsDefaultMode = Resolve(launchArguments, tileId, appId, s00proApplicationMode.Contacts);
        var tasksDefaultMode = Resolve(launchArguments, tileId, appId, s00proApplicationMode.Tasks);

        if (mailDefaultMode == calendarDefaultMode &&
            mailDefaultMode == contactsDefaultMode &&
            mailDefaultMode == tasksDefaultMode)
        {
            mode = mailDefaultMode;
            return true;
        }

        mode = default;
        return false;
    }
}
