using CommunityToolkit.Mvvm.ComponentModel;
using s00pro.Core.Domain.Enums;

namespace s00pro.Dialogs;

public partial class CustomMessageDialogInformationContainer : ObservableObject
{
    [ObservableProperty]
    public partial bool IsDontAskChecked { get; set; }

    public CustomMessageDialogInformationContainer(string title, string description, s00proCustomMessageDialogIcon icon, bool isDontAskAgainEnabled)
    {
        Title = title;
        Description = description;
        Icon = icon;
        IsDontAskAgainEnabled = isDontAskAgainEnabled;
    }

    public string Title { get; }
    public string Description { get; }
    public s00proCustomMessageDialogIcon Icon { get; }
    public bool IsDontAskAgainEnabled { get; }
}
