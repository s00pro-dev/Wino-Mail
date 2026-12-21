using System;
using s00pro.Core.Domain.Entities.Shared;

namespace s00pro.Core.Domain.Exceptions;

public class ImapClientPoolException : Exception
{
    public ImapClientPoolException()
    {
    }

    public ImapClientPoolException(string message, CustomServerInformation customServerInformation) : base(message)
    {
        CustomServerInformation = customServerInformation;
    }

    public ImapClientPoolException(string message) : base(message)
    {
    }

    public ImapClientPoolException(Exception innerException) : base(innerException.Message, innerException)
    {
    }

    public CustomServerInformation CustomServerInformation { get; }
}
