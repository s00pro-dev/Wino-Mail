using s00pro.Mail.Controls.Core;
using s00pro.Mail.Controls.Core.IntelligenceTileBar;
using s00pro.Mail.Controls.AccountIcon;

namespace s00pro.Mail.Controls.Playground.Models;

public static class MailListPlaygroundFormat
{
    public static IContactPicture ContactPicture(IMailListSourceItem item) => (IContactPicture)item;

    public static string Subject(IMailListSourceItem item) => ((MailListPlaygroundItem)item).Subject;

    public static string Sender(IMailListSourceItem item) => ((MailListPlaygroundItem)item).Sender;

    public static string Preview(IMailListSourceItem item) => ((MailListPlaygroundItem)item).Preview;

    public static string ChevronGlyph(bool isExpanded) => isExpanded ? s00proIconCodes.ChevronDown : s00proIconCodes.ChevronRight;

    public static IReadOnlyList<s00proIntelligenceTile> IntelligenceTiles(IMailListSourceItem item)
        => ((MailListPlaygroundItem)item).IntelligenceTiles;
}
