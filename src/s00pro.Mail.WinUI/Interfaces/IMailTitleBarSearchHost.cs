using System.Collections.Generic;
using System.Threading.Tasks;
using s00pro.Mail.Controls.Core.SearchBar;

namespace s00pro.Mail.WinUI.Interfaces;

public interface IMailTitleBarSearchHost : ITitleBarSearchHost
{
    Task OnMailSearchSubmittedAsync(SearchBarSubmittedEventArgs args);
}
