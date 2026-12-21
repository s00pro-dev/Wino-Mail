using System;
using s00pro.Core.Domain.Enums;

namespace s00pro.Core.Domain.Models.Synchronization;

public class TaskSynchronizationOptions
{
    public Guid Id { get; } = Guid.NewGuid();
    public Guid AccountId { get; set; }
    public TaskSynchronizationType Type { get; set; }
    public Guid? TaskListId { get; set; }
}
