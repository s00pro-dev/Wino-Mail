using System.Collections.Generic;
using System.Linq;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Authentication;

public sealed record ProviderAuthorizationRequest(
    bool IncludeMail,
        bool IncludeCalendar,
        IReadOnlyCollection<ProviderFeature> Features,
        bool IncludeContacts = false,
        bool IncludeTasks = false)
{
    public static ProviderAuthorizationRequest ForAccount(
        MailAccount account,
        IReadOnlyCollection<ProviderFeature> features = null)
        => new(
            account?.IsMailAccessGranted != false,
            account?.IsCalendarAccessGranted == true,
              features?.Distinct().ToArray() ?? [],
              account?.IsContactAccessGranted == true,
              account?.IsTaskAccessGranted == true);
}
