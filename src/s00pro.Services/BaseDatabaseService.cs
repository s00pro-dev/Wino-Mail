using CommunityToolkit.Mvvm.Messaging;
using SQLite;
using s00pro.Core.Domain.Interfaces;

namespace s00pro.Services;

public class BaseDatabaseService
{
    protected IMessenger Messenger => WeakReferenceMessenger.Default;
    protected SQLiteAsyncConnection Connection => _databaseService.Connection;

    private readonly IDatabaseService _databaseService;

    public BaseDatabaseService(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public void ReportUIChange<TMessage>(TMessage message) where TMessage : class, IUIMessage
        => Messenger.Send(message);
}
