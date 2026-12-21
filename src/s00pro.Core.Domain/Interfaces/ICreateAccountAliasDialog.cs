using s00pro.Core.Domain.Entities.Mail;

namespace s00pro.Core.Domain.Interfaces;

public interface ICreateAccountAliasDialog
{
    public MailAccountAlias CreatedAccountAlias { get; set; }
}
