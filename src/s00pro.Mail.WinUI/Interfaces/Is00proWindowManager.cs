using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WinUIEx;
using s00pro.Mail.WinUI.Models;

namespace s00pro.Mail.WinUI.Interfaces;

public interface Is00proWindowManager
{
    event EventHandler<WindowEx?> ActiveWindowChanged;
    event EventHandler<WindowEx> WindowRemoved;

    WindowEx? ActiveWindow { get; }
    WindowEx CreateWindow(s00proWindowKind kind, Func<WindowEx> factory, string? name = null);

    /// <summary>
    /// Brings the window of the given kind to the front, creating it through <paramref name="factory"/>
    /// when it does not exist yet. A new window gets the active theme applied before it is shown,
    /// so it never flashes with the wrong resources or backdrop.
    /// </summary>
    Task<WindowEx> ShowThemedWindowAsync(s00proWindowKind kind, Func<WindowEx> factory, string? name = null);
    WindowEx? GetWindow(s00proWindowKind kind, string? name = null);
    WindowEx? GetWindow(string name);
    IReadOnlyList<WindowEx> GetWindows();
    void ActivateWindow(WindowEx window);
    bool ActivateWindow(s00proWindowKind kind, string? name = null);
    void HideWindow(WindowEx window);
    bool HideWindow(s00proWindowKind kind, string? name = null);
    void CloseAllWindows();
}
