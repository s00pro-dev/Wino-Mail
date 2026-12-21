using s00pro.Mail.ViewModels.Data;

namespace s00pro.Mail.ViewModels.Messages;

/// <summary>
/// Requests the composer to be opened for a draft that is not part of the active mail listing.
/// Listing selection is cleared and the composer is hosted in the rendering frame without the
/// draft being added to the list.
/// </summary>
public record ComposeDetachedDraftRequested(MailItemViewModel Draft);
