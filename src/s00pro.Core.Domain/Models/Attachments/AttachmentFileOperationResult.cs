#nullable enable
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Attachments;

public sealed record AttachmentFileOperationResult(
    AttachmentFileOperationStatus Status,
    string? FilePath = null,
    ContentTypeDetectionResult? Detection = null,
    string? ErrorMessage = null)
{
    public bool IsSuccess => Status == AttachmentFileOperationStatus.Succeeded;
}
