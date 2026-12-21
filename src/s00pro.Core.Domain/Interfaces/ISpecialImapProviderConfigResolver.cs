using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Models.Accounts;

namespace s00pro.Core.Domain.Interfaces;

public interface ISpecialImapProviderConfigResolver
{
    CustomServerInformation GetServerInformation(MailAccount account, AccountCreationDialogResult dialogResult);
}
