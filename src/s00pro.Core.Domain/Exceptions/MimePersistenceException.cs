using System;

namespace s00pro.Core.Domain.Exceptions;

public class MimePersistenceException : Exception
{
    public MimePersistenceException(string message) : base(message) { }
}
