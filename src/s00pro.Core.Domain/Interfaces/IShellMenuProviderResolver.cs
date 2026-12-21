using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

/// <summary>Resolves a mode provider only when the shell first visits that mode.</summary>
public interface IShellMenuProviderResolver
{
    IShellMenuProvider Resolve(s00proApplicationMode mode);
}
