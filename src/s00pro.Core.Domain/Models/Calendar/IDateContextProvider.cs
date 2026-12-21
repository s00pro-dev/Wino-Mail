using System;
using System.Globalization;

namespace s00pro.Core.Domain.Models.Calendar;

public interface IDateContextProvider
{
    CultureInfo Culture { get; }
    TimeZoneInfo TimeZone { get; }
    DateOnly GetToday();
}
