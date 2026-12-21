#nullable enable
namespace s00pro.Core.Domain.Enums;

public enum ContentTypeDetectionStatus
{
    NotInspected,
    Detected,
    LowConfidence,
    Unavailable,
    Failed
}
