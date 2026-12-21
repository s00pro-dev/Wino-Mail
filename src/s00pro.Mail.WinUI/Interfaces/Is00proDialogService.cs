using System;
using System.Threading.Tasks;
using s00pro.Core.Domain.Interfaces;
using s00pro.Dialogs;
using s00pro.Editor;

namespace s00pro.Mail.WinUI.Interfaces;

/// <summary>
/// Windows-only dialogs. Every ContentDialog in the WinUI head is created and presented by
/// <see cref="s00pro.Services.DialogService"/>; this interface exposes the ones whose inputs or
/// results are WinUI or editor types that the shared <c>IMailDialogService</c> cannot carry.
/// </summary>
public interface Is00proDialogService
{
    /// <summary>
    /// Confirmation for an action that is hard to undo. Cancel is the default button, so Enter does not confirm it.
    /// </summary>
    Task<bool> ShowCautiousConfirmationDialogAsync(string title, string message, string confirmButtonText);

    Task<EditorLinkCommandArgs?> ShowEditorLinkDialogAsync(string url, string text, bool isImageSelected);

    Task<EditorImagePropertiesCommandArgs?> ShowEditorImagePropertiesDialogAsync(string altText, string linkUrl);

    Task<EditorTableCommandArgs?> ShowEditorTableDialogAsync();

    /// <summary>
    /// Shows the privacy policy before relay-based sync is turned on. <paramref name="acceptAsync"/> records the
    /// acceptance; the dialog closes only when it succeeds.
    /// </summary>
    /// <returns>True when the policy was accepted.</returns>
    Task<bool> ShowRelayPolicyDialogAsync(Uri policyUri, Func<Task<bool>> acceptAsync);

    /// <summary>
    /// Opens the waiting surface for a browser sign-in on the main window without waiting for it to close.
    /// </summary>
    /// <returns>The open dialog, or null when it could not be shown because another dialog owns the window.</returns>
    ExternalBrowserAuthenticationDialog? OpenExternalBrowserAuthenticationDialog(ExternalBrowserAuthenticationRequest request, Action cancelRequested);
}
