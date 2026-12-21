using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Selectors;

public partial class Customs00proMessageDialogIconSelector : DataTemplateSelector
{
    public DataTemplate InfoIconTemplate { get; set; } = null!;
    public DataTemplate WarningIconTemplate { get; set; } = null!;
    public DataTemplate QuestionIconTemplate { get; set; } = null!;
    public DataTemplate ErrorIconTemplate { get; set; } = null!;

    protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
    {
        if (item == null) return InfoIconTemplate;

        if (item is s00proCustomMessageDialogIcon icon)
        {
            switch (icon)
            {
                case s00proCustomMessageDialogIcon.Information:
                    return InfoIconTemplate;
                case s00proCustomMessageDialogIcon.Warning:
                    return WarningIconTemplate;
                case s00proCustomMessageDialogIcon.Error:
                    return ErrorIconTemplate;
                case s00proCustomMessageDialogIcon.Question:
                    return QuestionIconTemplate;
                default:
                    throw new Exception("Unknown custom message dialog icon.");
            }
        }
        return base.SelectTemplateCore(item, container) ?? InfoIconTemplate;
    }
}
