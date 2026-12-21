#nullable enable
using s00pro.Core.Domain.Models.PushRelay;

namespace s00pro.Core.Domain.Interfaces;

/// <summary>Platform description of this device for the relay: platform value, user-visible name and OS version.</summary>
public interface IPushRelayDeviceInfo
{
    PushRelayDeviceDescriptor Describe();
}
