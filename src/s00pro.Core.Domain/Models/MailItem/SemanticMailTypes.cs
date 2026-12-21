using System;
using System.Collections.Generic;

namespace s00pro.Core.Domain.Models.MailItem;

public enum MailBodyFormat
{
    PlainText,
    Html
}

public sealed record MailBodyContent(MailBodyFormat Format, string Content);

public sealed record MailBodyLocator(string? ProviderMessageId, string? RemoteMessageId, string? ImapUid, string? ImapUidValidity, string? RemoteFolderId);

public sealed record SemanticMailAttachment(string Filename, string MimeType);

public sealed record SemanticMailContent(
    MailBodyContent Content,
    IReadOnlyList<MailAddress> From,
    IReadOnlyList<string> To,
    IReadOnlyList<string> Cc,
    IReadOnlyList<SemanticMailAttachment> Attachments);

public sealed record MailAddress(string Address, string? Name);
