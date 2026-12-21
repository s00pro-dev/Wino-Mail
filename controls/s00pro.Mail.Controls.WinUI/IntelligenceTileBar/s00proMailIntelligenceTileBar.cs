using System.Collections.Generic;
using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using s00pro.Mail.Controls.Core.IntelligenceTileBar;

namespace s00pro.Mail.Controls.IntelligenceTileBar;

public sealed partial class s00proMailIntelligenceTileBar : Control
{
    public s00proMailIntelligenceTileBar()
    {
        this.DefaultStyleKey = typeof(s00proMailIntelligenceTileBar);
    }

    public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register(
        nameof(Items),
        typeof(IEnumerable<s00proIntelligenceTile>),
        typeof(s00proMailIntelligenceTileBar),
        new PropertyMetadata(null));

    public IEnumerable<s00proIntelligenceTile> Items
    {
        get => (IEnumerable<s00proIntelligenceTile>)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    [GeneratedDependencyProperty(DefaultValue = false)]
    public partial bool IsCompact { get; set; }
}