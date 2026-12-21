using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MailKit.Net.Pop3;
using MailKit.Net.Smtp;
using s00pro.Core.Diagnostics;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Exceptions;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Connectivity;
using s00pro.Core.Integration;

namespace s00pro.Core.Services;

public sealed class MailServerTestService : IMailServerTestService
{
    private readonly IServerCertificateTrustService _certificateTrustService;

    public MailServerTestService(IServerCertificateTrustService certificateTrustService = null)
    {
        _certificateTrustService = certificateTrustService;
    }

    public async Task TestImapAsync(CustomServerInformation serverInformation)
    {
        using var protocolLogStream = new MemoryStream();
        var protocol = "IMAP";

        try
        {
            var poolOptions = ImapClientPoolOptions.CreateTestPool(
                serverInformation,
                () => new s00proProtocolLogger(protocolLogStream, MailProtocol.Imap),
                _certificateTrustService);

            await using (var clientPool = new ImapClientPool(poolOptions))
            {
                // This call will make sure that everything is authenticated + connected successfully.
                var client = await clientPool.GetClientAsync();

                clientPool.Release(client);
            }

            // Test SMTP connectivity.
            protocol = "SMTP";
            using var smtpProtocolLogger = new s00proProtocolLogger(protocolLogStream, MailProtocol.Smtp);
            using var smtpClient = new SmtpClient(smtpProtocolLogger);
            if (!smtpClient.IsConnected)
                await MailKitSmtpConnectionPolicy.ConnectAndAuthenticateAsync(
                    smtpClient,
                    serverInformation,
                    _certificateTrustService).ConfigureAwait(false);

            await smtpClient.DisconnectAsync(true).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            var actualError = ex.GetBaseException().Message;
            var message = string.IsNullOrWhiteSpace(actualError)
                ? $"{protocol} server validation failed."
                : $"{protocol} server validation failed: {actualError}";

            throw new ImapValidationException(
                message,
                Encoding.UTF8.GetString(protocolLogStream.ToArray()),
                ex);
        }
    }

    public async Task<Pop3ConnectivityTestResult> TestPop3Async(
        CustomServerInformation serverInformation,
        CancellationToken cancellationToken = default)
    {
        using var protocolLogStream = new MemoryStream();

        try
        {
            using var protocolLogger = new s00proProtocolLogger(protocolLogStream, MailProtocol.Pop3);
            using var client = new Pop3Client(protocolLogger);
            await MailKitPop3ConnectionPolicy.ConnectAndAuthenticateAsync(
                client, serverInformation, _certificateTrustService, cancellationToken).ConfigureAwait(false);

            if (!client.SupportsUids)
                throw new NotSupportedException("This POP3 server does not support UIDL. s00pro requires stable UIDL identifiers to prevent duplicate or incorrect messages.");

            await client.GetMessageUidsAsync(cancellationToken).ConfigureAwait(false);
            await client.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
            return Pop3ConnectivityTestResult.Success();
        }
        catch (MailServerCertificateException ex)
        {
            return new Pop3ConnectivityTestResult(false, false, ex.Message, null, ex.Failure);
        }
        catch (Exception ex)
        {
            var reason = ex.GetBaseException().Message;
            var wrapped = new Pop3ValidationException(
                string.IsNullOrWhiteSpace(reason) ? "POP3 server validation failed." : $"POP3 server validation failed: {reason}",
                Encoding.UTF8.GetString(protocolLogStream.ToArray()),
                ex);
            return Pop3ConnectivityTestResult.Failure(wrapped);
        }
    }
}
