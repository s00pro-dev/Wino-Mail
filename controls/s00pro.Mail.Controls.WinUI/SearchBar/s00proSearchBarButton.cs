using Microsoft.UI.Input;
using Microsoft.UI.Xaml.Controls;

namespace s00pro.Mail.Controls.SearchBar;

/// <summary>
/// Keeps inline search actions on the standard arrow cursor when hosted inside a TextBox template.
/// </summary>
public sealed partial class s00proSearchBarButton : Button
{
    /// <summary>
    /// Initializes a new instance of the <see cref="s00proSearchBarButton"/> class.
    /// </summary>
    public s00proSearchBarButton()
    {
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Arrow);
    }
}
