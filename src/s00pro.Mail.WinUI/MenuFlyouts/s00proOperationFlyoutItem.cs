using System;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Folders;
using s00pro.Core.Domain.Models.Menus;
using s00pro.Helpers;
using s00pro.Mail.WinUI.Controls;

namespace s00pro.MenuFlyouts;

public partial class s00proOperationFlyoutItem<TOperationMenuItem> : MenuFlyoutItem, IDisposable where TOperationMenuItem : IMenuOperation
{
    public TOperationMenuItem Operation { get; set; }
    Action<TOperationMenuItem> Clicked { get; set; }

    public s00proOperationFlyoutItem(TOperationMenuItem operationMenuItem, Action<TOperationMenuItem> clicked)
    {
        Operation = operationMenuItem;
        IsEnabled = operationMenuItem.IsEnabled;

        MenuFlyoutLanguageHelper.Apply(this);

        if (Operation is FolderOperationMenuItem folderOperationMenuItem)
        {
            var internalOperation = folderOperationMenuItem.Operation;

            Icon = new s00proFontIcon() { Icon = XamlHelpers.GetPathGeometry(internalOperation) };
            Text = XamlHelpers.GetOperationString(internalOperation);
        }
        else if (Operation is MailOperationMenuItem mailOperationMenuItem)
        {
            var internalOperation = mailOperationMenuItem.Operation;

            Icon = new s00proFontIcon() { Icon = XamlHelpers.Gets00proIconGlyph(internalOperation) };
            Text = XamlHelpers.GetOperationString(internalOperation);
        }

        Clicked = clicked;
        Click += MenuClicked;
    }

    private void MenuClicked(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
    {
        Clicked(Operation);
    }

    public void Dispose()
    {
        Click -= MenuClicked;
    }
}
