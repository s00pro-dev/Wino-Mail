using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.ViewModels.Collections;
using s00pro.Mail.ViewModels.Data;
using global::s00pro.Mail.Controls.Core;

namespace s00pro.Mail.WinUI.Controls.ListView;

public partial class s00proMailItemContainerStyleSelector : StyleSelector
{
    public Style? ThreadStyle { get; set; }
    public Style? MailItemStyle { get; set; }
    public Style? ThreadStyleWithoutSwipe { get; set; }
    public Style? MailItemStyleWithoutSwipe { get; set; }
    public bool IsSwipeActionsEnabled { get; set; } = true;

    protected override Style SelectStyleCore(object item, DependencyObject container)
    {
        if (item is global::s00pro.Mail.Controls.Core.MailListRow row)
        {
            return row.IsThreadHead
                ? ResolveStyle(
                    IsSwipeActionsEnabled,
                    ThreadStyle,
                    ThreadStyleWithoutSwipe,
                    nameof(global::s00pro.Mail.Controls.Core.MailListRowKind.ThreadHead))
                : ResolveStyle(
                    IsSwipeActionsEnabled,
                    MailItemStyle,
                    MailItemStyleWithoutSwipe,
                    row.Kind.ToString());
        }

        if (item is MailItemViewModel)
        {
            return ResolveStyle(
                IsSwipeActionsEnabled,
                MailItemStyle,
                MailItemStyleWithoutSwipe,
                nameof(MailItemViewModel));
        }

        return base.SelectStyleCore(item, container);
    }

    private static Style ResolveStyle(bool isSwipeActionsEnabled, Style? swipeStyle, Style? noSwipeStyle, string itemTypeName)
    {
        var resolvedStyle = isSwipeActionsEnabled ? swipeStyle : noSwipeStyle;

        return resolvedStyle ?? throw new Exception($"Missing style for {itemTypeName}");
    }
}
