using CommunityToolkit.Mvvm.Messaging;
using s00pro.Core.Domain.Entities.Calendar;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Models.Requests;
using s00pro.Messaging.Client.Calendar;

namespace s00pro.Core.Requests.Calendar;

/// <summary>
/// Outlook-specific request to decline a calendar event invitation.
/// In Outlook, declined events are removed from the calendar by the API after synchronization,
/// so this request sends a delete notification to remove the event from the UI.
/// </summary>
public record OutlookDeclineEventRequest(CalendarItem Item, string ResponseMessage = null) : CalendarRequestBase(Item)
{
    private readonly CalendarItemStatus _previousStatus = Item.Status;

    public override CalendarSynchronizerOperation Operation => CalendarSynchronizerOperation.DeclineEvent;

    /// <summary>
    /// After successful decline, we need to resync to confirm the event is removed.
    /// </summary>
    public override int ResynchronizationDelay => 2000;

    public override void ApplyUIChanges()
    {
        // In Outlook, declined events are deleted from the calendar after sync
        // Send deleted message to remove from UI immediately
        WeakReferenceMessenger.Default.Send(new CalendarItemDeleted(Item, EntityUpdateSource.ClientUpdated));
    }

    public override void RevertUIChanges()
    {
        // If decline fails, restore the previous status and re-add the event
        Item.Status = _previousStatus;
        WeakReferenceMessenger.Default.Send(new CalendarItemAdded(Item, EntityUpdateSource.ClientReverted));
    }
}
