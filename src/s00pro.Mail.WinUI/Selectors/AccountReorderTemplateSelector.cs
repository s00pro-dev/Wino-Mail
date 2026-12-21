using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.ViewModels.Data;

namespace s00pro.Selectors;

public partial class AccountReorderTemplateSelector : DataTemplateSelector
{
    public DataTemplate? AccountGroupReorderTemplate { get; set; }
    public DataTemplate? RootAccountReorderTemplate { get; set; }

    protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
    {
        if (item is AccountReorderItem { IsGroup: true })
            return AccountGroupReorderTemplate ?? throw new ArgumentException(nameof(AccountGroupReorderTemplate));

        return RootAccountReorderTemplate ?? throw new ArgumentException(nameof(RootAccountReorderTemplate));
    }
}
