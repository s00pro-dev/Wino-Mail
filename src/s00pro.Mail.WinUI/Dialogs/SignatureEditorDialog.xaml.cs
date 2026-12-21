using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Interfaces;
using s00pro.Editor;
using s00pro.Helpers;
using s00pro.Mail.WinUI;

namespace s00pro.Dialogs;

public sealed partial class SignatureEditorDialog : ContentDialog
{
    public AccountSignature Result = null!;

    public SignatureEditorDialog()
    {
        InitializeComponent();
        WebViewEditor.IsEditorDarkMode = s00proApplication.Current.UnderlyingThemeService.IsUnderlyingThemeDark();

        SignatureNameTextBox.Header = Translator.SignatureEditorDialog_SignatureName_TitleNew;

        // TODO: Should be added additional logic to enable/disable primary button when webview content changed.
        IsPrimaryButtonEnabled = true;
    }

    public SignatureEditorDialog(AccountSignature signatureModel)
    {
        InitializeComponent();
        WebViewEditor.IsEditorDarkMode = s00proApplication.Current.UnderlyingThemeService.IsUnderlyingThemeDark();

        Result = new AccountSignature
        {
            Id = signatureModel.Id,
            Name = signatureModel.Name,
            MailAccountId = signatureModel.MailAccountId,
            HtmlBody = signatureModel.HtmlBody
        };

        SignatureNameTextBox.Text = Result.Name.Trim();
        SignatureNameTextBox.Header = string.Format(Translator.SignatureEditorDialog_SignatureName_TitleEdit, Result.Name);

        // TODO: Should be added additional logic to enable/disable primary button when webview content changed.
        IsPrimaryButtonEnabled = true;
    }

    private async void SignatureDialogOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        WebViewEditor.Restarted += WebViewEditor_Restarted;
        await LoadSignatureAsync();
    }

    private async void WebViewEditor_Restarted(object? sender, EventArgs e) => await LoadSignatureAsync();

    private async Task LoadSignatureAsync()
    {
        var preferences = s00proApplication.Current.Services.GetRequiredService<IPreferencesService>();

        try
        {
            await WebViewEditor.SetDefaultTypographyAsync(preferences.ComposerFont, preferences.ComposerFontSize);
            await WebViewEditor.RenderHtmlAsync(Result?.HtmlBody ?? string.Empty);
        }
        catch (ObjectDisposedException)
        {
            // The dialog closed before the editor started.
        }
        catch (Exception exception) when (s00proMailEditor.IsStartupFailure(exception))
        {
            WebViewEditor.ReportInitializationFailure(exception);
        }
    }

    private void DialogClosed(ContentDialog sender, ContentDialogClosedEventArgs args)
    {
        WebViewEditor.Restarted -= WebViewEditor_Restarted;
        WebViewEditor.Dispose();
    }

    private async void SaveClicked(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        string newSignature;

        try
        {
            newSignature = await WebViewEditor.GetHtmlBodyAsync() ?? string.Empty;
        }
        catch (ObjectDisposedException)
        {
            return;
        }
        catch (Exception exception) when (s00proMailEditor.IsStartupFailure(exception))
        {
            WebViewEditor.ReportInitializationFailure(exception);
            return;
        }

        if (Result == null)
        {
            Result = new AccountSignature
            {
                Id = Guid.NewGuid(),
                Name = SignatureNameTextBox.Text.Trim(),
                HtmlBody = newSignature
            };
        }
        else
        {
            Result.Name = SignatureNameTextBox.Text.Trim();
            Result.HtmlBody = newSignature;
        }

        Hide();
    }

    private void CancelClicked(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        Hide();
    }

    private void SignatureNameTextBoxTextChanged(object sender, TextChangedEventArgs e) => IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(SignatureNameTextBox.Text);

    private void EditorLinkOpenRequested(object? sender, Uri uri) => EditorLinkLauncher.Open(uri);
}
