using System.Collections.Generic;
using System.Text.Json.Serialization;
using s00pro.Core.Domain.Models.AutoDiscovery;
using s00pro.Core.Domain.Models.Personalization;
using s00pro.Core.Domain.Models.Reader;

namespace s00pro.Core.Domain.Models;

[JsonSerializable(typeof(AutoDiscoverySettings))]
[JsonSerializable(typeof(CustomThemeMetadata))]
[JsonSerializable(typeof(WebViewMessage))]
[JsonSerializable(typeof(List<ImageInfo>))]
public partial class DomainModelsJsonContext : JsonSerializerContext;
