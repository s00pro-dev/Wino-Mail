using Android.Content;
using Android.Graphics;
using s00pro.Core.Domain.Enums;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Infrastructure;

/// <summary>
/// Forwards to <see cref="s00proIcons"/> in controls/s00pro.Presentation.Android, which owns the s00proIcons fonts. New code
/// uses <see cref="s00proIcons"/> directly; this shim keeps the existing onboarding pages compiling.
/// </summary>
public static class s00proIconFonts
{
    public static Typeface Mono(Context context) => s00proIcons.Mono(context);

    /// <summary>The colorful font for the appearance of <paramref name="context"/>.</summary>
    public static Typeface Colorful(Context context) => s00proIcons.Colorful(context);

    public static string Glyph(s00proIconGlyph icon) => s00proIcons.Glyph(icon);

    public static bool IsDark(Context context) => s00proColors.IsDark(context);

    /// <summary>"glyph  text" with the glyph drawn in <paramref name="typeface"/>, for buttons that carry a s00pro icon.</summary>
    public static Java.Lang.ICharSequence WithGlyph(s00proIconGlyph icon, string text, Typeface typeface) => s00proIcons.WithGlyph(icon, text, typeface);
}
