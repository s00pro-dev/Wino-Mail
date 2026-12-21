namespace s00pro.Mail.Controls.ModeSwitcher;

/// <summary>
/// Raised when the user picks a mode by pointer or keyboard. Programmatic
/// <see cref="s00proModeSwitcher.SelectedItem"/> changes do not raise it.
/// </summary>
public sealed class s00proModeSwitcherItemInvokedEventArgs(s00proModeSwitcherItem item) : EventArgs
{
    public s00proModeSwitcherItem Item { get; } = item;
}
