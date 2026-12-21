using Microsoft.UI.Xaml.Controls;

namespace s00pro.Mail.Controls.IntelligenceProgressRing;

public sealed partial class s00proIntelligenceProgressRing : Control
{
    public s00proIntelligenceProgressRing()
    {
        this.DefaultStyleKey = typeof(s00proIntelligenceProgressRing);
    }

    public string Animation { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
