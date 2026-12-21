using s00pro.Views.Abstract;

namespace s00pro.Views.Settings;

public sealed partial class WidgetsLiveTilesSettingsPage : WidgetsLiveTilesSettingsPageAbstract
{
    public WidgetsLiveTilesSettingsPage()
    {
        InitializeComponent();
    }

    public override void OnLanguageChanged()
    {
        base.OnLanguageChanged();

        Bindings.Update();
    }
}
