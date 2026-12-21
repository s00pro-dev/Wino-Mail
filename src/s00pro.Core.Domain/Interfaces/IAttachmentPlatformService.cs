using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Models.Attachments;

namespace s00pro.Core.Domain.Interfaces;

public interface IAttachmentPlatformService
{
    Task<AttachmentFileOperationResult> OpenReceivedAsync(string localPath, CancellationToken cancellationToken = default);
    Task<AttachmentFileOperationResult> ApplySavePolicyAsync(string localPath, CancellationToken cancellationToken = default);
}
