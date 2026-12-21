using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Menus;

public class MailOperationMenuItem : MenuOperationItemBase<MailOperation>
{
    private MailOperationMenuItem(MailOperation operation, bool isEnabled, bool isSecondaryMenuItem)
        : base(operation, isEnabled, isSecondaryMenuItem)
    { }

    public static MailOperationMenuItem Create(MailOperation operation, bool isEnabled = true, bool isSecondaryMenuItem = false)
        => new MailOperationMenuItem(operation, isEnabled, isSecondaryMenuItem);
}
