using MimeKit;

namespace s00pro.Core.Domain.Models.MailItem;

/// <summary>
/// Encapsulates MimeMessage and the path to the file.
/// </summary>
public record MimeMessageInformation(MimeMessage MimeMessage, string Path);
