using System.Threading;
using System.Threading.Tasks;
using MimeKit;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Interfaces;

public interface ISmtpTransport
{
    Task<MimeMessage> SendAsync(
        MailAccount account,
        MimeMessage draftMessage,
        CancellationToken cancellationToken = default);
}
