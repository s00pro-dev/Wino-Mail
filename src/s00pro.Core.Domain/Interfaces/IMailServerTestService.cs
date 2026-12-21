using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Models.Connectivity;

namespace s00pro.Core.Domain.Interfaces;

/// <summary>
/// Answers whether s00pro can connect to and authenticate against a custom mail server.
/// </summary>
public interface IMailServerTestService
{
    /// <summary>
    /// Connects and authenticates against the IMAP and SMTP servers. Throws <see cref="s00pro.Core.Domain.Exceptions.ImapValidationException"/> on failure.
    /// </summary>
    Task TestImapAsync(CustomServerInformation serverInformation);

    /// <summary>
    /// Connects and authenticates against the POP3 server and verifies UIDL support.
    /// </summary>
    Task<Pop3ConnectivityTestResult> TestPop3Async(CustomServerInformation serverInformation, CancellationToken cancellationToken = default);
}
