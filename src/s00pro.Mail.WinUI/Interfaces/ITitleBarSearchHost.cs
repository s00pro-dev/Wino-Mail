using System.Collections.ObjectModel;
using System.Threading.Tasks;
using s00pro.Mail.Controls.Core.SearchBar;
using s00pro.Mail.WinUI.Models;

namespace s00pro.Mail.WinUI.Interfaces;

public interface ITitleBarSearchHost
{
    SearchBarMode SearchMode { get; }
    string SearchText { get; set; }
    ObservableCollection<TitleBarSearchSuggestion> SearchSuggestions { get; }

    Task OnTitleBarSearchTextChangedAsync();
    void OnTitleBarSearchSuggestionChosen(TitleBarSearchSuggestion suggestion);
    Task OnTitleBarSearchSubmittedAsync(string queryText, TitleBarSearchSuggestion? chosenSuggestion);
}
