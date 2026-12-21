using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;
using s00pro.Messaging.Client.Calendar;

namespace s00pro.Core.Requests.Calendar;

/// <summary>
/// Request to delete a calendar event on the server.
/// </summary>
public record DeleteCalendarEventRequest(CalendarItem Item) : CalendarRequestBase(Item)
{
    public override CalendarSynchronizerOperation Operation => CalendarSynchronizerOperation.DeleteEvent;

    /// <summary>
    /// After successful deletion, resync to confirm the event was removed.
    /// </summary>
    public override int ResynchronizationDelay => 2000;

    public override void ApplyUIChanges()
    {
        // Notify UI that the event was deleted
        WeakReferenceMessenger.Default.Send(new CalendarItemDeleted(Item, EntityUpdateSource.ClientUpdated));
    }

    public override void RevertUIChanges()
    {
        // If deletion fails, we should notify the UI to add it back
        WeakReferenceMessenger.Default.Send(new CalendarItemAdded(Item, EntityUpdateSource.ClientReverted));
    }
}
