#nullable enable
using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.PushRelay;

/// <summary>
/// This install's device identity at the s00pro Mail API: the id the API and the relay share, the opaque secret that
/// gets relay tokens without a s00pro Account, and the s00pro Account the device is linked to, when any. Stored in the
/// platform secure store; never roams.
/// </summary>
public sealed record PushRelayDeviceCredential(
    Guid DeviceId,
    string Secret,
    string Platform,
    DeviceAttestationKind AttestationKind,
    string? AttestationKeyId,
    Guid? Linkeds00proUserId,
    DateTime CreatedUtc)
{
    /// <summary>Never prints the secret.</summary>
    public override string ToString()
        => $"PushRelayDeviceCredential {{ DeviceId = {DeviceId}, Platform = {Platform}, Attestation = {AttestationKind}, Linked = {Linkeds00proUserId is not null} }}";
}
