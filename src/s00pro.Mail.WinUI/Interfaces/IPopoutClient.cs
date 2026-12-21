using System;
using s00pro.Mail.WinUI.Models;

namespace s00pro.Mail.WinUI.Interfaces;

public interface IPopoutClient
{
    bool SupportsPopOut { get; }
    event EventHandler<PopOutRequestedEventArgs> PopOutRequested;
    event EventHandler<PopoutHostActionRequestedEventArgs> HostActionRequested;
    HostedPopoutDescriptor GetPopoutDescriptor();
    void OnPopoutStateChanged(bool isPoppedOut);
}
