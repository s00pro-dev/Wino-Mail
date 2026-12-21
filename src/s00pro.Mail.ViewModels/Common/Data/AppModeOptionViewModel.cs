#nullable enable
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Accounts;

namespace s00pro.Core.ViewModels.Data;

/// <summary>
/// One row of the "App modes" settings group: whether the mode is offered by an account and
/// whether the user keeps it in the switcher.
/// </summary>
public sealed partial class AppModeOptionViewModel : ObservableObject
{
    private readonly Action<s00proApplicationMode, bool> _setHidden;
    private bool _isApplying;
    private bool _isAvailable;
    private bool _isShown;
    private bool _canToggle;
    private string _description = string.Empty;

    public AppModeOptionViewModel(s00proApplicationMode mode, Action<s00proApplicationMode, bool> setHidden)
    {
        Mode = mode;
        _setHidden = setHidden;
    }

    public s00proApplicationMode Mode { get; }

    public string Title => GetDisplayName(Mode);

    public s00proIconGlyph Icon => Mode switch
    {
        s00proApplicationMode.Calendar => s00proIconGlyph.Calendar,
        s00proApplicationMode.Contacts => s00proIconGlyph.People,
        s00proApplicationMode.Tasks => s00proIconGlyph.CheckmarkCircle,
        s00proApplicationMode.Settings => s00proIconGlyph.Settings,
        _ => s00proIconGlyph.Mail
    };

    public bool IsAvailable
    {
        get => _isAvailable;
        private set => SetProperty(ref _isAvailable, value);
    }

    public bool CanToggle
    {
        get => _canToggle;
        private set => SetProperty(ref _canToggle, value);
    }

    public string Description
    {
        get => _description;
        private set => SetProperty(ref _description, value);
    }

    public bool IsShown
    {
        get => _isShown;
        set
        {
            if (!SetProperty(ref _isShown, value) || _isApplying)
                return;

            _setHidden(Mode, !value);
        }
    }

    public void Apply(AppModeVisibility visibility)
    {
        _isApplying = true;

        try
        {
            IsAvailable = visibility.IsAvailable(Mode);
            IsShown = visibility.IsVisible(Mode) && IsAvailable;
            CanToggle = IsAvailable && (!IsShown || visibility.CanHide(Mode));
            Description = !IsAvailable
                ? Translator.SettingsPersonalization_AppModes_UnavailableDescription
                : !IsShown
                    ? Translator.SettingsPersonalization_AppModes_HiddenDescription
                    : CanToggle
                        ? Translator.SettingsPersonalization_AppModes_ShownDescription
                        : Translator.SettingsPersonalization_AppModes_LastVisibleDescription;
        }
        finally
        {
            _isApplying = false;
        }
    }

    public static string GetDisplayName(s00proApplicationMode mode) => mode switch
    {
        s00proApplicationMode.Calendar => Translator.KeyboardShortcuts_ModeCalendar,
        s00proApplicationMode.Contacts => Translator.ContactsPage_Title,
        s00proApplicationMode.Tasks => Translator.ToDoPage_Title,
        s00proApplicationMode.Settings => Translator.MenuSettings,
        _ => Translator.KeyboardShortcuts_ModeMail
    };
}
