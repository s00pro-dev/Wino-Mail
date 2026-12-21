using System;

namespace s00pro.Core.Domain.Exceptions;

public class CustomThemeCreationFailedException : Exception
{
    public CustomThemeCreationFailedException(string message) : base(message)
    {
    }
}
