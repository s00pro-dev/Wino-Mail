using System;

namespace s00pro.Core.Domain.Models.Launch;

public sealed record MailFolderLaunchRequest(Guid AccountId, Guid FolderId);
