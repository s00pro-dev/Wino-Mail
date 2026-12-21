using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Synchronizers.Errors;
using s00pro.Core.Synchronizers.Errors.Outlook;

namespace s00pro.Core.Services;

public class OutlookSynchronizerErrorHandlingFactory : SynchronizerErrorHandlingFactory, IOutlookSynchronizerErrorHandlerFactory
{
    public OutlookSynchronizerErrorHandlingFactory(OutlookAuthenticationFailedHandler authenticationFailedHandler,
                                                 ObjectCannotBeDeletedHandler objectCannotBeDeleted,
                                                 EntityNotFoundHandler entityNotFoundHandler,
                                                 DeltaTokenExpiredHandler deltaTokenExpiredHandler,
                                                 OutlookRateLimitHandler outlookRateLimitHandler)
    {
        RegisterHandler(authenticationFailedHandler);
        RegisterHandler(outlookRateLimitHandler);
        RegisterHandler(objectCannotBeDeleted);
        RegisterHandler(entityNotFoundHandler);
        RegisterHandler(deltaTokenExpiredHandler);
    }
}
