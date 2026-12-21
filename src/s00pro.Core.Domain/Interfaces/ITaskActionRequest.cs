using System;
using s00pro.Core.Domain.Entities.Shared;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Interfaces;

public interface ITaskActionRequest : IRequestBase
{
    Guid MailAccountId { get; }
    Guid? TaskListId { get; }
    Guid? TaskId { get; }
    Guid? TaskGroupId { get; }
    TaskSynchronizerOperation Operation { get; }
}
