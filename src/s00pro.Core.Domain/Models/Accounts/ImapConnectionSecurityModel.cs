using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Accounts;

public class ImapConnectionSecurityModel(ImapConnectionSecurity imapConnectionSecurity, string displayName)
{
    public ImapConnectionSecurity ImapConnectionSecurity { get; } = imapConnectionSecurity;
    public string DisplayName { get; } = displayName;
}
