using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

public interface IShortcutPlatformService
{
    ModifierKeys PrimaryCommandModifier { get; }
    bool IsShiftKeyPressed();
}
