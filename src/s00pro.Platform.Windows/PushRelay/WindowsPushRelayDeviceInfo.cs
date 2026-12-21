#nullable enable
using System;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.PushRelay;

namespace s00pro.Platform.Windows.PushRelay;

/// <summary>Describes this Windows device to the relay: machine name and OS version, each at most 64 characters.</summary>
public sealed class WindowsPushRelayDeviceInfo : IPushRelayDeviceInfo
{
    private const int MaxLength = 64;

    public PushRelayDeviceDescriptor Describe()
        => new(PushRelayPlatforms.Windows,
            Truncate(GetMachineName()),
            Truncate("Windows " + Environment.OSVersion.Version));

    private static string? GetMachineName()
    {
        try
        {
            return Environment.MachineName;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    private static string? Truncate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        value = value.Trim();
        return value.Length <= MaxLength ? value : value[..MaxLength];
    }
}
