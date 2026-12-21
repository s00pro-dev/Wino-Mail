using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Synchronizers.Errors;
using s00pro.Core.Synchronizers.Errors.Imap;

namespace s00pro.Core.Services;

/// <summary>
/// Factory for handling IMAP synchronizer errors.
/// Registers and routes errors to appropriate handlers.
/// </summary>
public class ImapSynchronizerErrorHandlingFactory : SynchronizerErrorHandlingFactory, IImapSynchronizerErrorHandlerFactory
{
    public ImapSynchronizerErrorHandlingFactory(
        ImapConnectionLostHandler connectionLostHandler,
        ImapAuthenticationFailedHandler authFailedHandler,
        EntityNotFoundHandler entityNotFoundHandler,
        ImapFolderNotFoundHandler folderNotFoundHandler,
        ImapProtocolErrorHandler protocolErrorHandler)
    {
        // Order matters - more specific handlers should be registered first
        RegisterHandler(authFailedHandler);
        RegisterHandler(entityNotFoundHandler);
        RegisterHandler(folderNotFoundHandler);
        RegisterHandler(connectionLostHandler);
        RegisterHandler(protocolErrorHandler); // Most generic, registered last
    }
}
