using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.CardDav;

namespace s00pro.Core.Domain.Interfaces;

public interface IDavTransport
{
    Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        DavAuthenticationProfile authentication,
        CancellationToken cancellationToken = default);
}
