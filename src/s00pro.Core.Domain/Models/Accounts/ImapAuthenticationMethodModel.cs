using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Accounts;

public class ImapAuthenticationMethodModel(ImapAuthenticationMethod imapAuthenticationMethod, string displayName)
{
    public ImapAuthenticationMethod ImapAuthenticationMethod { get; } = imapAuthenticationMethod;
    public string DisplayName { get; } = displayName;
}
