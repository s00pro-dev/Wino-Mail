using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;
using s00pro.Messaging.Client.Calendar;

namespace s00pro.Core.Requests.Calendar;

/// <summary>
/// Request to tentatively accept a calendar event invitation on the server.
/// The calendar item status should be updated locally before queuing this request.
/// </summary>
public record TentativeEventRequest(CalendarItem Item, string ResponseMessage = null) : CalendarRequestBase(Item)
{
    private readonly CalendarItemStatus _previousStatus = Item.Status;

    public override CalendarSynchronizerOperation Operation => CalendarSynchronizerOperation.TentativeEvent;

    /// <summary>
    /// After successful tentative acceptance, we need to resync to get updated status.
    /// </summary>
    public override int ResynchronizationDelay => 2000;

    public override void ApplyUIChanges()
    {
        // Update the item status locally
        Item.Status = CalendarItemStatus.Tentative;
        
        // Notify UI that the event status was updated
        WeakReferenceMessenger.Default.Send(new CalendarItemUpdated(Item, EntityUpdateSource.ClientUpdated));
    }

    public override void RevertUIChanges()
    {
        // If tentative acceptance fails, revert to the previous status
        Item.Status = _previousStatus;
        WeakReferenceMessenger.Default.Send(new CalendarItemUpdated(Item, EntityUpdateSource.ClientReverted));
    }
}
