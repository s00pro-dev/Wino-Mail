using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Extensions;

public static class MailProviderTypeExtensions
{
    public static bool IsCustomMailProvider(this MailProviderType providerType)
        => providerType is MailProviderType.IMAP4 or MailProviderType.POP3;

    public static bool SupportsRemoteFolderSynchronization(this MailProviderType providerType)
        => providerType is MailProviderType.Outlook or MailProviderType.Gmail or MailProviderType.IMAP4;

    public static bool SupportsPushSynchronization(this MailProviderType providerType)
        => providerType is MailProviderType.Outlook or MailProviderType.Gmail or MailProviderType.IMAP4;

    public static bool UsesLocalMailState(this MailProviderType providerType)
        => providerType == MailProviderType.POP3;
}
