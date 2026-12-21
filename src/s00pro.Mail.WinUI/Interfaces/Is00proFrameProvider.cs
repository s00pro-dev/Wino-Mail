using Microsoft.UI.Xaml.Controls;
using s00pro.Core.Domain.Enums;

namespace s00pro.Mail.WinUI.Interfaces;

public interface Is00proFrameProvider
{
    Frame? GetFrame(NavigationReferenceFrame frameType);
}
