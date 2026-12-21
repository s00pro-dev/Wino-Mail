using System.Text.Json.Serialization;
using s00pro.Core.Domain.Models.Connectivity;

namespace s00pro.Services;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(KnownImapProviderCatalogDocument))]
internal sealed partial class KnownImapProviderCatalogJsonContext : JsonSerializerContext;
