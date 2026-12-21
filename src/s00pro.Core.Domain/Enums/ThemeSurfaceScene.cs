namespace s00pro.Core.Domain.Enums;

/// <summary>
/// The miniature s00pro surface a theme color is previewed on. Each scene draws only the
/// area the matching resource key actually paints in the application.
/// </summary>
public enum ThemeSurfaceScene
{
    Window,
    Navigation,
    Workspace,
    MailListHeader,
    ReadingPane,
    CalendarGrid
}
