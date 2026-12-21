using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MimeKit;
using Serilog;
using s00pro.Core.Diagnostics;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Integration;

namespace s00pro.Core.Services;

public sealed class MailKitSmtpTransport : ISmtpTransport
{
    private readonly IApplicationConfiguration _applicationConfiguration;
    private readonly IServerCertificateTrustService _certificateTrustService;
    private readonly ILogger _logger = Log.ForContext<MailKitSmtpTransport>();

    public MailKitSmtpTransport(
        IApplicationConfiguration applicationConfiguration,
        IServerCertificateTrustService certificateTrustService)
    {
        _applicationConfiguration = applicationConfiguration;
        _certificateTrustService = certificateTrustService;
    }

    public async Task<MimeMessage> SendAsync(
        MailAccount account,
        MimeMessage draftMessage,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(account.ServerInformation);
        ArgumentNullException.ThrowIfNull(draftMessage);

        using var smtpClient = account.IsProtocolLogEnabled
            ? new SmtpClient(s00proProtocolLogger.CreateAccountLogger(
                _applicationConfiguration.ApplicationDataFolderPath,
                account.Id,
                MailProtocol.Smtp))
            : new SmtpClient();

        await MailKitSmtpConnectionPolicy.ConnectAndAuthenticateAsync(
            smtpClient,
            account.ServerInformation,
            _certificateTrustService,
            cancellationToken).ConfigureAwait(false);

        var smtpMessage = CreateSmtpMessage(draftMessage);
        await smtpClient.SendAsync(smtpMessage, cancellationToken).ConfigureAwait(false);

        try
        {
            await smtpClient.DisconnectAsync(true, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.Warning(ex,
                "SMTP accepted a message, but disconnect failed for account {AccountId}.",
                account.Id);
        }

        return smtpMessage;
    }

    public static MimeMessage CreateSmtpMessage(MimeMessage draftMessage)
    {
        ArgumentNullException.ThrowIfNull(draftMessage);

        using var stream = new MemoryStream();
        draftMessage.WriteTo(stream);
        stream.Position = 0;

        var smtpMessage = MimeMessage.Load(stream);
        smtpMessage.Headers.Remove(Constants.s00proLocalDraftHeader);
        smtpMessage.Headers.Remove(Constants.Legacys00proLocalDraftHeader);
        smtpMessage.Headers.Remove("X-s00pro-Draft-Revision");
        return smtpMessage;
    }
}
