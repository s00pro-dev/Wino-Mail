using System;

namespace s00pro.Core.Domain.Exceptions;

public sealed class CalendarEventComposeValidationException : Exception
{
    public CalendarEventComposeValidationException(string message) : base(message)
    {
    }
}
