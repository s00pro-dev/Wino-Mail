using System;

namespace s00pro.Core.Domain.Exceptions;

public class SynchronizerEntityNotFoundException : Exception
{
    public SynchronizerEntityNotFoundException(string message) : base(message)
    {
    }
}
