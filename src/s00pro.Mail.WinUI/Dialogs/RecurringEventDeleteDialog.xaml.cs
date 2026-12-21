using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;

namespace s00pro.Dialogs;

public sealed partial class RecurringEventDeleteDialog : ContentDialog
{
    public CalendarEventTargetType? Result { get; private set; }

    public RecurringEventDeleteDialog()
    {
        InitializeComponent();
    }

    private void PrimaryButtonClicked(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        Result = SeriesOption.IsChecked == true
            ? CalendarEventTargetType.Series
            : CalendarEventTargetType.Single;
    }
}
