using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Synchronizers.Errors;
using s00pro.Core.Synchronizers.Errors.Gmail;

namespace s00pro.Core.Services;

/// <summary>
/// Factory for handling Gmail synchronizer errors.
/// Registers and routes errors to appropriate handlers.
/// </summary>
public class GmailSynchronizerErrorHandlingFactory : SynchronizerErrorHandlingFactory, IGmailSynchronizerErrorHandlerFactory
{
    public GmailSynchronizerErrorHandlingFactory(
        GmailAuthenticationFailedHandler authenticationFailedHandler,
        GmailQuotaExceededHandler quotaExceededHandler,
        GmailRateLimitHandler rateLimitHandler,
        GmailHistoryExpiredHandler historyExpiredHandler,
        EntityNotFoundHandler entityNotFoundHandler)
    {
        // Order matters - more specific handlers should be registered first
        RegisterHandler(authenticationFailedHandler);
        RegisterHandler(quotaExceededHandler);
        RegisterHandler(historyExpiredHandler);
        RegisterHandler(rateLimitHandler);
        RegisterHandler(entityNotFoundHandler);
    }
}
