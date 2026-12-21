using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Mail;
using s00pro.Core.Domain.Models.MailItem;

namespace s00pro.Core.Domain.Interfaces;

public interface IDraftSaveService
{
    Task<bool> SaveAsync(DraftUpdateSnapshot snapshot, MailCopy metadata);
}
