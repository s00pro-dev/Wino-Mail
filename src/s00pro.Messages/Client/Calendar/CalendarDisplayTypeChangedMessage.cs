using s00pro.Core.Domain.Enums;

namespace s00pro.Messaging.Client.Calendar;

/// <summary>
/// Raised when calendar type is changed like Day,Week,Month etc.
/// </summary>
/// <param name="NewDisplayType">New type.</param>
public record CalendarDisplayTypeChangedMessage(CalendarDisplayType NewDisplayType);
