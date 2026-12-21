#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Accounts;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Mail.ViewModels;

namespace s00pro.Shell.ViewModels;

/// <summary>
/// The Windows s00proAppShell.ActivateMode sequence for native shells (Mac, iPhone, iPad and Android), over the shared
/// <see cref="s00proAppShellViewModel"/>: record the mode, release the outgoing provider's menu, clear the content host,
/// let the new provider navigate its root page (Mail awaits its first folder route) and then publish its menu. A mode
/// whose root page is not built yet leaves the content empty rather than failing. The shell supplies how its content is
/// cleared and how errors are reported.
/// </summary>
public sealed class ShellModeActivator(s00proAppShellViewModel viewModel, IStatePersistanceService state, Action<Exception> reportError)
{
    /// <summary>The mode on screen, or null before the first activation.</summary>
    public s00proApplicationMode? ActiveMode { get; private set; }

    /// <summary>
    /// The mode to start in: the persisted mode unless it is Settings, unavailable or hidden in Settings, else the first
    /// switchable mode that is none of those. Starting in a hidden mode and leaving it once visibility is known raced:
    /// Mail's root page could land after the fallback mode's and stay on screen under the other mode's menu.
    /// </summary>
    public static s00proApplicationMode StartMode(IStatePersistanceService state, Func<s00proApplicationMode, bool>? isAvailable = null,
        IReadOnlyCollection<s00proApplicationMode>? hiddenModes = null)
    {
        bool CanStart(s00proApplicationMode mode)
            => mode != s00proApplicationMode.Settings && isAvailable?.Invoke(mode) != false && hiddenModes?.Contains(mode) != true;

        if (CanStart(state.ApplicationMode)) return state.ApplicationMode;
        foreach (var mode in AppModeVisibility.SwitchableModes)
            if (CanStart(mode)) return mode;
        return s00proApplicationMode.Mail;
    }

    /// <summary>The mode's title in the shell's own language (window and app bar titles).</summary>
    public static string ModeTitle(s00proApplicationMode mode) => mode switch
    {
        s00proApplicationMode.Calendar => Translator.KeyboardShortcuts_ModeCalendar,
        s00proApplicationMode.Contacts => Translator.ContactsPage_Title,
        s00proApplicationMode.Tasks => Translator.ToDoPage_Title,
        _ => Translator.KeyboardShortcuts_ModeMail
    };

    /// <summary>
    /// Switches to <paramref name="mode"/>. Settings is never a mode and is ignored.
    /// </summary>
    /// <param name="isShowingMode">
    /// True when the shell still shows the active mode's content; re-activating it then only passes a new parameter to
    /// the provider. Null treats the active mode as shown.
    /// </param>
    /// <param name="clearContent">Releases and removes the shell's content page.</param>
    /// <param name="modeTitle">The title the shell records for the mode; null uses <see cref="ModeTitle"/>.</param>
    /// <returns>True when the mode was activated and its menu published.</returns>
    public async Task<bool> ActivateAsync(s00proApplicationMode mode, ShellModeActivationContext? context, Func<Task> clearContent,
        IDispatcher dispatcher, Func<bool>? isShowingMode = null, Func<s00proApplicationMode, string>? modeTitle = null)
    {
        context ??= new ShellModeActivationContext { IsInitialActivation = false };
        if (mode == s00proApplicationMode.Settings) return false;
        IShellMenuProvider provider;
        try { provider = viewModel.GetProvider(mode); }
        catch (Exception exception) { reportError(exception); return false; }

        if (ActiveMode == mode && (isShowingMode?.Invoke() ?? true))
        {
            if (context.Parameter is not null) provider.ActivateShellMenu(context);
            return false;
        }

        state.ApplicationMode = mode;
        state.AppModeTitle = (modeTitle ?? ModeTitle)(mode);
        state.CoreWindowTitle = string.Empty;
        viewModel.SetShellMenu(null);
        if (ActiveMode is { } previous && viewModel.TryGetProvider(previous, out var outgoing) && outgoing is not null)
        {
            try { outgoing.ReleaseShellMenu(); }
            catch (Exception exception) { reportError(exception); }
        }
        ActiveMode = mode;
        viewModel.SetCurrentMode(mode);
        await clearContent();
        if (!ReferenceEquals(provider.Dispatcher, dispatcher)) provider.Dispatcher = dispatcher;
        try
        {
            // Mail awaits its first folder route; the other modes navigate through the router themselves.
            if (provider is MailAppShellViewModel mail) await mail.InitializeNavigationAsync(NavigationMode.New, context);
            else provider.ActivateShellMenu(context);
        }
        catch (Exception exception) { reportError(exception); }
        if (ActiveMode != mode) return false;
        viewModel.SetShellMenu(provider);
        return true;
    }
}
