namespace s00pro.Mail.Controls.Core.HoverActions;

public sealed record HoverActionCommandRequest(
    HoverActionKind Action,
    MailListRow Row);
