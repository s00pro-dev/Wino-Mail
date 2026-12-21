using Windows.ApplicationModel;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Activation;

internal static class AppEntryConstants
{
    public const string MailApplicationId = "App";
    public const string CalendarApplicationId = "CalendarApp";
    public const string ContactsApplicationId = "ContactsApp";
    public const string ToDoApplicationId = "ToDoApp";
    public const string MailLaunchArgument = "--s00pro-mail";
    public const string CalendarLaunchArgument = "--s00pro-calendar";
    public const string ContactsLaunchArgument = "--s00pro-contacts";
    public const string ToDoLaunchArgument = "--s00pro-todo";

    public static string GetModeLaunchArgument(s00proApplicationMode mode)
        => mode switch
        {
            s00proApplicationMode.Calendar => CalendarLaunchArgument,
            s00proApplicationMode.Contacts => ContactsLaunchArgument,
            s00proApplicationMode.Tasks => ToDoLaunchArgument,
            s00proApplicationMode.Settings => "--mode=settings",
            _ => MailLaunchArgument
        };

    public static string? GetPackagedApplicationId(s00proApplicationMode mode)
        => mode switch
        {
            s00proApplicationMode.Calendar => CalendarApplicationId,
            s00proApplicationMode.Contacts => ContactsApplicationId,
            s00proApplicationMode.Tasks => ToDoApplicationId,
            s00proApplicationMode.Mail => MailApplicationId,
            _ => null
        };

    public static string GetAppUserModelId(string packageFamilyName, s00proApplicationMode mode)
        => $"{packageFamilyName}!{GetPackagedApplicationId(mode) ?? MailApplicationId}";

    public static string GetAppUserModelId(s00proApplicationMode mode)
        => GetAppUserModelId(Package.Current.Id.FamilyName, mode);
}
