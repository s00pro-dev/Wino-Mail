#nullable enable
namespace s00pro.Core.Domain.Enums;

public enum AttachmentFileOperationStatus
{
    Succeeded,
    Cancelled,
    ConfirmationRequired,
    PolicyBlocked,
    Failed,
    Unavailable
}
