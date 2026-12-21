using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Exceptions;

public class InvalidMoveTargetException(InvalidMoveTargetReason reason) : Exception
{
    public InvalidMoveTargetReason Reason { get; } = reason;
}
