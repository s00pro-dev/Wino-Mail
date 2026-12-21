#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Serilog;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Attachments;

namespace s00pro.Services;

/// <summary>Content-type detection without ML: reports unavailable so attachments fall back to declared mime type.</summary>
public sealed class ContentTypeDetectionService : IContentTypeDetectionService
{
    private static readonly HashSet<string> GenericMimeTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/octet-stream",
        "binary/octet-stream",
        "application/unknown",
        "unknown/unknown"
    };

    public async ValueTask<ContentTypeDetectionResult> DetectAsync(
        Stream content,
        string fileName,
        string? declaredMimeType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        return new ContentTypeDetectionResult(
            ContentTypeDetectionStatus.Unavailable,
            null,
            null,
            null,
            null,
            0.0,
            [],
            false,
            false,
            null,
            null);
    }

    private static bool IsSpecificMimeType(string? mimeType) =>
        !string.IsNullOrWhiteSpace(mimeType) && !GenericMimeTypes.Contains(mimeType);
}
