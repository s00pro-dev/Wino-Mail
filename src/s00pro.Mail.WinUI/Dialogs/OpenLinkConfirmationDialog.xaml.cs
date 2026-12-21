using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Models.Reader;

namespace s00pro.Dialogs;

/// <summary>
/// Shows where a link from a message goes, with the tracking parameters s00pro removed struck through.
/// </summary>
public sealed partial class OpenLinkConfirmationDialog : ContentDialog
{
    public OpenLinkConfirmationDialog(string? linkText, Uri originalUri, Uri cleanedUri, int removedParameterCount, string? browserName)
    {
        InitializeComponent();

        IntroText.Text = OpenLinkConfirmationText.GetIntro(linkText);

        if (cleanedUri.IsAbsoluteUri)
        {
            DestinationBaseRun.Text = cleanedUri.GetLeftPart(UriPartial.Query);
            RemovedParametersRun.Text = OpenLinkConfirmationText.GetRemovedQuery(originalUri, cleanedUri);
            DestinationFragmentRun.Text = cleanedUri.Fragment;
        }
        else
        {
            DestinationBaseRun.Text = cleanedUri.OriginalString;
        }

        var footer = OpenLinkConfirmationText.GetFooter(removedParameterCount, browserName);
        FooterText.Text = footer;
        FooterPanel.Visibility = string.IsNullOrEmpty(footer) ? Visibility.Collapsed : Visibility.Visible;
    }
}
