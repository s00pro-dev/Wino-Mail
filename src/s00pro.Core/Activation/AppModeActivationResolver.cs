#nullable enable
using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Activation;

public static class AppModeActivationResolver
{
    public static s00proApplicationMode Resolve(string? launchArguments, string? tileId, string? appId, s00proApplicationMode defaultMode = s00proApplicationMode.Mail)
    {
        if (TryResolveFromText(launchArguments, defaultMode, out var mode))
            return mode;

        if (TryResolveFromText(tileId, defaultMode, out mode))
            return mode;

        if (TryResolveFromText(appId, defaultMode, out mode))
            return mode;

        return defaultMode;
    }

    private static bool TryResolveFromText(string? value, s00proApplicationMode defaultMode, out s00proApplicationMode mode)
    {
        mode = defaultMode;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (Contains(value, "--mode=toggle-default") ||
            Contains(value, "mode=toggle-default"))
        {
            mode = GetOpposite(defaultMode);
            return true;
        }

        if (Contains(value, "--s00pro-calendar") ||
            Contains(value, "s00pro-calendar") ||
            Contains(value, "--mode=calendar") ||
            Contains(value, "mode=calendar") ||
            Contains(value, "calendarapp") ||
            EqualsToken(value, "calendar"))
        {
            mode = s00proApplicationMode.Calendar;
            return true;
        }

        if (Contains(value, "--s00pro-todo") ||
            Contains(value, "s00pro-todo") ||
            Contains(value, "--mode=tasks") ||
            Contains(value, "mode=tasks") ||
            Contains(value, "todoapp") ||
            Contains(value, "tasksapp") ||
            EqualsToken(value, "todo") ||
            EqualsToken(value, "tasks"))
        {
            mode = s00proApplicationMode.Tasks;
            return true;
        }

        if (Contains(value, "--s00pro-people") ||
            Contains(value, "s00pro-people") ||
            Contains(value, "--mode=people") ||
            Contains(value, "mode=people") ||
            Contains(value, "peopleapp") ||
            EqualsToken(value, "people") ||
            Contains(value, "s00pro-contacts") ||
            Contains(value, "--mode=contacts") ||
            Contains(value, "mode=contacts") ||
            Contains(value, "contactsapp") ||
            EqualsToken(value, "contacts"))
        {
            mode = s00proApplicationMode.Contacts;
            return true;
        }

        if (Contains(value, "s00pro-settings") ||
            Contains(value, "--mode=settings") ||
            Contains(value, "mode=settings") ||
            Contains(value, "settingsapp") ||
            EqualsToken(value, "settings"))
        {
            mode = s00proApplicationMode.Settings;
            return true;
        }

        if (Contains(value, "--s00pro-mail") ||
            Contains(value, "s00pro-mail") ||
            Contains(value, "--mode=mail") ||
            Contains(value, "mode=mail") ||
            Contains(value, "!app") ||
            Contains(value, "mailapp") ||
            EqualsToken(value, "app") ||
            EqualsToken(value, "mail"))
        {
            mode = s00proApplicationMode.Mail;
            return true;
        }

        return false;
    }

    private static bool Contains(string source, string token)
        => source.Contains(token, StringComparison.OrdinalIgnoreCase);

    private static bool EqualsToken(string source, string token)
        => string.Equals(source.Trim(), token, StringComparison.OrdinalIgnoreCase);

    private static s00proApplicationMode GetOpposite(s00proApplicationMode defaultMode)
        => defaultMode switch
        {
            s00proApplicationMode.Mail => s00proApplicationMode.Calendar,
            s00proApplicationMode.Calendar => s00proApplicationMode.Mail,
            _ => s00proApplicationMode.Mail
        };
}
