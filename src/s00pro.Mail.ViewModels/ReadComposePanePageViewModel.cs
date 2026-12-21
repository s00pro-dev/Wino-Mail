using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Browsers;
using s00pro.Core.Domain.Models.Navigation;
using s00pro.Core.Domain.Models.Translations;
using s00pro.Core.Services;
using s00pro.Messaging.Client.Navigation;

namespace s00pro.Mail.ViewModels;

public partial class ReadComposePanePageViewModel : MailBaseViewModel
{
    public IPreferencesService PreferencesService { get; set; }
    public List<string> AvailableFonts => FontService.GetFonts();
    public List<AppLanguageModel> AvailableSpellCheckLanguages { get; }

    [ObservableProperty]
    [NotifyPropertyChangedRecipients]
    public partial string CurrentReaderFont { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedRecipients]
    public partial int CurrentReaderFontSize { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedRecipients]
    public partial string CurrentComposerFont { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedRecipients]
    public partial int CurrentComposerFontSize { get; set; }

    [ObservableProperty]
    public partial AppLanguageModel? CurrentSpellCheckLanguage { get; set; }

    private static readonly MailContentTheme[] ReaderContentThemes =
        [MailContentTheme.FollowApplication, MailContentTheme.Light, MailContentTheme.Dark];
    private static readonly MailDarkModeMethod[] ReaderDarkModeMethods =
        [MailDarkModeMethod.Adaptive, MailDarkModeMethod.Inverted];

    public List<string> ReaderContentThemeOptions { get; } =
    [
        Translator.SettingsReaderMessageColors_FollowApplication,
        Translator.SettingsReaderMessageColors_AlwaysLight,
        Translator.SettingsReaderMessageColors_AlwaysDark
    ];

    [ObservableProperty]
    public partial int SelectedReaderContentThemeIndex { get; set; }

    [ObservableProperty]
    public partial int SelectedReaderDarkModeMethodIndex { get; set; }

    public ReadComposePanePageViewModel(IMailDialogService dialogService,
                                    IPreferencesService preferencesService,
                                    ITranslationService translationService)
    {
        PreferencesService = preferencesService;
        AvailableSpellCheckLanguages = translationService.GetAvailableLanguages();

        CurrentReaderFont = preferencesService.ReaderFont;
        CurrentReaderFontSize = preferencesService.ReaderFontSize;

        CurrentComposerFont = preferencesService.ComposerFont;
        CurrentComposerFontSize = preferencesService.ComposerFontSize;
        CurrentSpellCheckLanguage = AvailableSpellCheckLanguages.Find(language =>
            string.Equals(language.Code, preferencesService.ComposerSpellCheckLanguageCode, System.StringComparison.OrdinalIgnoreCase));

        SelectedReaderContentThemeIndex = Math.Max(0, Array.IndexOf(ReaderContentThemes, preferencesService.ReaderContentTheme));
        SelectedReaderDarkModeMethodIndex = Math.Max(0, Array.IndexOf(ReaderDarkModeMethods, preferencesService.ReaderDarkModeMethod));
    }

    partial void OnSelectedReaderContentThemeIndexChanged(int value)
    {
        if (value < 0 || value >= ReaderContentThemes.Length) return;

        if (PreferencesService.ReaderContentTheme != ReaderContentThemes[value])
            PreferencesService.ReaderContentTheme = ReaderContentThemes[value];
    }

    partial void OnSelectedReaderDarkModeMethodIndexChanged(int value)
    {
        if (value < 0 || value >= ReaderDarkModeMethods.Length) return;

        if (PreferencesService.ReaderDarkModeMethod != ReaderDarkModeMethods[value])
            PreferencesService.ReaderDarkModeMethod = ReaderDarkModeMethods[value];
    }

    [RelayCommand]
    private void OpenReaderActions()
        => Messenger.Send(new BreadcrumbNavigationRequested(Translator.ReaderActions_Title, s00proPage.ReaderActionsPage));

    partial void OnCurrentReaderFontChanged(string value)
    {
        if (PreferencesService.ReaderFont != value)
        {
            PreferencesService.ReaderFont = value;
        }
    }

    partial void OnCurrentReaderFontSizeChanged(int value)
    {
        if (PreferencesService.ReaderFontSize != value)
        {
            PreferencesService.ReaderFontSize = value;
        }
    }

    partial void OnCurrentComposerFontChanged(string value)
    {
        if (PreferencesService.ComposerFont != value)
        {
            PreferencesService.ComposerFont = value;
        }
    }

    partial void OnCurrentComposerFontSizeChanged(int value)
    {
        if (PreferencesService.ComposerFontSize != value)
        {
            PreferencesService.ComposerFontSize = value;
        }
    }

    partial void OnCurrentSpellCheckLanguageChanged(AppLanguageModel? value)
    {
        if (value != null && PreferencesService.ComposerSpellCheckLanguageCode != value.Code)
        {
            PreferencesService.ComposerSpellCheckLanguageCode = value.Code;
        }
    }
}
