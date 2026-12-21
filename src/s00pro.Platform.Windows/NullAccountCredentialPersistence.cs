using System;
using System.Threading;
using System.Threading.Tasks;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Platform.Windows;

public sealed class NullAccountCredentialPersistence : IAccountCredentialPersistence
{
    public Task<CustomServerInformation> PrepareServerInformationForStorageAsync(
        CustomServerInformation information, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Account credential persistence is not available in this build.");

    public Task RestoreServerInformationSecretsAsync(
        CustomServerInformation information, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Account credential persistence is not available in this build.");

    public Task DeleteMailAccountSecretsAsync(Guid accountId, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Account credential persistence is not available in this build.");

    public Task DeleteSupersededSecretsAsync(
        Guid accountId, string? previousStoredValue, string? currentStoredValue, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Account credential persistence is not available in this build.");
}