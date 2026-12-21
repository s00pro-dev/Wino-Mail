using System;
using System.Linq;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Accounts;
using s00pro.Core.Domain.Models.Connectivity;

namespace s00pro.Services;

public class SpecialImapProviderConfigResolver(IKnownImapProviderCatalog catalog) : ISpecialImapProviderConfigResolver
{
    public CustomServerInformation GetServerInformation(MailAccount account, AccountCreationDialogResult dialogResult)
    {
        var details = dialogResult.SpecialImapProviderDetails;
        var provider = catalog.GetBySpecialProvider(details.SpecialImapProvider)
            ?? throw new System.InvalidOperationException($"No known IMAP provider configuration exists for '{details.SpecialImapProvider}'.");

        // A region only swaps hosts and DAV endpoints; the first one is the default when none was chosen.
        var region = ResolveRegion(provider, details.RegionId);

        // A custom-domain address only receives and sends; the provider signs in with its own address.
        var loginAddress = string.IsNullOrWhiteSpace(details.LoginAddress)
            ? details.Address
            : details.LoginAddress.Trim();

        var resolvedConfig = new CustomServerInformation
        {
            IncomingServer = region?.IncomingHost ?? provider.Incoming.Host,
            IncomingServerPort = provider.Incoming.Port.ToString(System.Globalization.CultureInfo.InvariantCulture),
            IncomingServerType = CustomIncomingServerType.IMAP4,
            IncomingServerSocketOption = provider.Incoming.Security,
            IncomingAuthenticationMethod = provider.Incoming.Authentication,
            IncomingServerUsername = catalog.ResolveUsername(provider.Incoming.UsernamePolicy, loginAddress),
            OutgoingServer = region?.OutgoingHost ?? provider.Outgoing.Host,
            OutgoingServerPort = provider.Outgoing.Port.ToString(System.Globalization.CultureInfo.InvariantCulture),
            OutgoingServerSocketOption = provider.Outgoing.Security,
            OutgoingAuthenticationMethod = provider.Outgoing.Authentication,
            OutgoingServerUsername = catalog.ResolveUsername(provider.Outgoing.UsernamePolicy, loginAddress),
            MaxConcurrentClients = provider.MaxConcurrentClients,
            ConnectionPolicyVersion = provider.ConnectionPolicyVersion,
            CalDavServiceUrl = region == null ? provider.CalDavServiceUrl : region.CalDavServiceUrl,
            CardDavServiceUrl = region == null ? provider.CardDavServiceUrl : region.CardDavServiceUrl
        };

        // Fill in account details.
        resolvedConfig.Address = details.Address;
        resolvedConfig.IncomingServerPassword = details.Password;
        resolvedConfig.OutgoingServerPassword = details.Password;
        resolvedConfig.DisplayName = details.SenderName;
        resolvedConfig.CalendarSupportMode = details.CalendarSupportMode;
        resolvedConfig.CalDavUsername = loginAddress;
        resolvedConfig.CalDavPassword = details.Password;

        var usesCalDavTasks = account.IsTaskAccessGranted && account.TaskIntegrationSource == AccountIntegrationSource.Dav;
        var requiresDavCredentials = details.CalendarSupportMode == ImapCalendarSupportMode.CalDav ||
            usesCalDavTasks ||
            account.IsContactAccessGranted && account.ContactIntegrationSource == AccountIntegrationSource.Dav;

        if (details.CalendarSupportMode != ImapCalendarSupportMode.CalDav && !usesCalDavTasks)
        {
            resolvedConfig.CalDavServiceUrl = string.Empty;
        }

        if (!requiresDavCredentials)
        {
            resolvedConfig.CalDavUsername = string.Empty;
            resolvedConfig.CalDavPassword = string.Empty;
        }

        return resolvedConfig;
    }

    private static KnownImapProviderRegion ResolveRegion(KnownImapProviderDefinition provider, string regionId)
    {
        if (provider.Regions == null || provider.Regions.Count == 0)
            return null;

        if (!string.IsNullOrWhiteSpace(regionId))
        {
            var match = provider.Regions.FirstOrDefault(region =>
                string.Equals(region.Id, regionId.Trim(), StringComparison.OrdinalIgnoreCase));
            if (match != null)
                return match;
        }

        return provider.Regions[0];
    }
}
