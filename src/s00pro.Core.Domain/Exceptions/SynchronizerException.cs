using System;

namespace s00pro.Core.Domain.Exceptions;

public class SynchronizerException : Exception
{
    public SynchronizerException(string message) : base(message)
    {
    }

    public SynchronizerException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
