using System;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Core.Domain.Models.Menus;

public class MenuOperationItemBase<TOperation> : IMenuOperation where TOperation : Enum
{
    protected MenuOperationItemBase(
        TOperation operation,
        bool isEnabled,
        bool isSecondaryMenuPreferred)
    {
        Operation = operation;
        IsEnabled = isEnabled;
        Identifier = operation.ToString();
        IsSecondaryMenuPreferred = isSecondaryMenuPreferred;
    }

    public TOperation Operation { get; }

    public string Identifier { get; }

    public bool IsEnabled { get; }

    public bool IsSecondaryMenuPreferred { get; }
}
