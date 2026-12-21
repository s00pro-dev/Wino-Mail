using System;
using System.Collections.Generic;

namespace s00pro.Core.Domain.Interfaces;

public interface IMailHashContainer
{
    IEnumerable<Guid> GetContainingIds();
}
