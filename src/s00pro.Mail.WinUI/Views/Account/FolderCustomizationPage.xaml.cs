using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.ViewModels.Data;
using s00pro.Views.Abstract;
using WinRT;

namespace s00pro.Views;

public sealed partial class FolderCustomizationPage : FolderCustomizationPageAbstract
{
    public FolderCustomizationPage()
    {
        InitializeComponent();
    }

    private async void ListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
    {
        await ViewModel.PersistLayoutAsync();
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private async void PinToggle_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is FolderCustomizationItemViewModel item)
        {
            await ViewModel.TogglePinAsync(item);
        }
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private async void Rename_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is FolderCustomizationItemViewModel item)
        {
            await ViewModel.RenameFolderAsync(item);
        }
    }

    [DynamicWindowsRuntimeCast(typeof(FrameworkElement))]
    private async void HideToggle_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is FolderCustomizationItemViewModel item)
        {
            await ViewModel.ToggleHiddenAsync(item);
        }
    }
}
