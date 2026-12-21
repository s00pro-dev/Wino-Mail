using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Helpers;
using s00pro.Mail.Controls.Core.ContextFlyout;
using s00pro.Mail.WinUI.Controls;

namespace s00pro.MenuFlyouts.Context;

public partial class FolderOperationFlyout : s00proOperationFlyout<FolderOperationMenuItem>
{
    public FolderOperationFlyout(IEnumerable<FolderOperationMenuItem> availableActions, TaskCompletionSource<FolderOperationMenuItem> completionSource) : base(availableActions, completionSource)
    {
        if (AvailableActions == null)
            return;

        var items = new List<ContextFlyoutMenuEntry>();
        foreach (var action in AvailableActions)
        {
            if (action.Operation == FolderOperation.Seperator)
            {
                items.Add(ContextFlyoutSeparatorEntry.Instance);
            }
            else
            {
                items.Add(new ContextFlyoutCommandEntry
                {
                    Text = XamlHelpers.GetOperationString(action.Operation),
                    Icon = CreateIcon(action.Operation),
                    IsEnabled = action.IsEnabled,
                    IsDestructive = action.Operation is FolderOperation.Delete or FolderOperation.Empty,
                    Command = new RelayCommand(() => MenuItemClicked(action), () => action.IsEnabled),
                    AutomationId = $"FolderContext{action.Operation}"
                });
            }
        }

        ItemsSource = items;
    }

    private static ContextFlyoutIcon? CreateIcon(FolderOperation operation)
        => new ContextFlyoutIcon(s00proIconGlyphs.GetGlyph(XamlHelpers.GetPathGeometry(operation)));
}
