using System.IO;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.CardDav;

namespace s00pro.Core.Domain.Interfaces;

public interface IDavMultistatusReader
{
    Task<DavMultistatus> ReadAsync(Stream stream, CancellationToken cancellationToken = default);
}
