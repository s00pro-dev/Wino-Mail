using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models;

public sealed record KeyboardShortcutSnapshot(
    Guid Id,
    s00proApplicationMode Mode,
    string Key,
    ModifierKeys ModifierKeys,
    KeyboardShortcutAction Action,
    DateTime CreatedAt);
