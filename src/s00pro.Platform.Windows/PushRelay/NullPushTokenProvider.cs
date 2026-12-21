#nullable enable
using System;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Platform.Windows.PushRelay;

/// <summary>Windows has no relay push channel yet: no token, and the change event is never raised.</summary>
public sealed class NullPushTokenProvider : IPushTokenProvider
{
    public bool IsPushChannelAvailable => false;
    public string? CurrentToken => null;
    public string? LastFailure => null;

    public event EventHandler? TokenChanged
    {
        add { }
        remove { }
    }
}
