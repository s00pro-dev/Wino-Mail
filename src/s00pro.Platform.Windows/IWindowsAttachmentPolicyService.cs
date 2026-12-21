#nullable enable
using System;

namespace s00pro.Platform.Windows;

public interface IWindowsAttachmentPolicyService
{
    void ApplySavePolicy(string localPath);
    void Execute(string localPath, IntPtr ownerWindow);
}
