using System.Collections.Generic;
using s00pro.Mail.Controls.Core.SearchBar;

namespace s00pro.Mail.WinUI.Interfaces;

public interface ISearchHistoryService
{
    IReadOnlyList<string> GetHistory(SearchBarMode mode);

    void Record(SearchBarMode mode, string query);

    void Clear(SearchBarMode mode);
}
