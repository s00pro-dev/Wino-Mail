using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.Controls.Playground.ViewModels;

namespace s00pro.Mail.Controls.Playground.Pages;

public sealed partial class ContactPicturePage : Page
{
    public ContactPicturePageViewModel ViewModel { get; } = new();

    public ContactPicturePage()
    {
        InitializeComponent();
    }
}
