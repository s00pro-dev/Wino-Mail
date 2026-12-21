using Android.Views;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Infrastructure;

/// <summary>
/// Forwards to <see cref="s00proInsets"/> in controls/s00pro.Presentation.Android. New code uses <see cref="s00proInsets"/>
/// directly; this shim keeps the existing pages compiling.
/// </summary>
public static class SystemBarInsets
{
    /// <summary>Pads <paramref name="view"/> by the system bar and cutout insets on every inset change.</summary>
    public static void Apply(View view, bool top = true, bool bottom = true) => s00proInsets.Apply(view, top, bottom);
}
