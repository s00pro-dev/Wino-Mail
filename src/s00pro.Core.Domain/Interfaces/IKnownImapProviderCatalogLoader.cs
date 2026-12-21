using System.IO;
using s00pro.Core.Domain.Models.Connectivity;

namespace s00pro.Core.Domain.Interfaces;

public interface IKnownImapProviderCatalogLoader
{
    KnownImapProviderCatalogDocument Load(Stream source);
}
