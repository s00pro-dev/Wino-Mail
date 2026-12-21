using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.Controls.HotKeyInput;

namespace s00pro.Mail.Controls.Playground.Pages;

public sealed partial class HotKeyInputPage : Page
{
    public HotKeyInputPage() => InitializeComponent();

    private void HotKeyInput_HotKeyCommitted(object? sender, HotKeyCommittedEventArgs e)
    {
        HotKeyInput.Key = e.Key;
        HotKeyInput.Modifiers = e.Modifiers;
        CommittedValue.Text = $"Committed: {s00proHotKeyInput.Format(e.Key, e.Modifiers)}";
    }
}
