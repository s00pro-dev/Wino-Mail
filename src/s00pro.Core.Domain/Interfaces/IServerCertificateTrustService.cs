using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

public interface IServerCertificateTrustService
{
    Task<MailServerCertificateTrust> GetTrustAsync(Guid accountId, MailServerProtocol protocol, string host, int port);
    Task SaveTrustsAsync(Guid accountId, IEnumerable<MailServerCertificateTrust> trusts);
    Task DeleteEndpointTrustAsync(Guid accountId, MailServerProtocol protocol, string host, int port);
    Task DeleteAccountTrustsAsync(Guid accountId);
}
