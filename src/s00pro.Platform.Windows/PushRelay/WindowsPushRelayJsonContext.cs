#nullable enable
using System.Text.Json.Serialization;
using s00pro.Core.Domain.Models.PushRelay;

namespace s00pro.Platform.Windows.PushRelay;

/// <summary>
/// Source-generated JSON for the stored relay device identity (Native AOT). s00pro.Platform.Windows does not reference
/// s00pro.Services, so it cannot use PushRelayJsonContext; the options match it so the file format is the same.
/// </summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(PushRelayDeviceIdentity))]
internal sealed partial class WindowsPushRelayJsonContext : JsonSerializerContext;
