using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;

namespace s00pro.Extensions;

public static class UIExtensions
{
    public static InfoBarSeverity AsMUXCInfoBarSeverity(this InfoBarMessageType messageType)
    {
        return messageType switch
        {
            InfoBarMessageType.Error => InfoBarSeverity.Error,
            InfoBarMessageType.Warning => InfoBarSeverity.Warning,
            InfoBarMessageType.Information => InfoBarSeverity.Informational,
            InfoBarMessageType.Success => InfoBarSeverity.Success,
            _ => InfoBarSeverity.Informational
        };
    }
}
