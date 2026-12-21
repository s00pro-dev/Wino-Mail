using s00pro.Mail.Controls.Core.AccountIcon;

namespace s00pro.Mail.Controls.AccountIcon;

internal static class AccountIconGlyphs
{
    /// <summary>
    /// Microsoft and Google are multi-color glyphs that ignore Foreground.
    /// A tinted icon (the account has its own color) uses their monochrome twins instead.
    /// </summary>
    public static string GetGlyph(AccountIconProvider provider, bool isTinted) => provider switch
    {
        AccountIconProvider.Microsoft => isTinted ? s00proIconCodes.MicrosoftMono : s00proIconCodes.Microsoft,
        AccountIconProvider.Google => isTinted ? s00proIconCodes.GoogleMono : s00proIconCodes.Google,
        AccountIconProvider.ICloud => s00proIconCodes.Apple,
        AccountIconProvider.Yahoo => s00proIconCodes.Yahoo,
        AccountIconProvider.Imap => s00proIconCodes.IMAP,
        _ => s00proIconCodes.IMAP,
    };
}
