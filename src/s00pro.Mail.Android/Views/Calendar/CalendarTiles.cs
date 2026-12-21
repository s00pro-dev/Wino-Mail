using Android.Content;
using Android.Graphics;
using Itenso.TimePeriod;
using s00pro.Calendar.ViewModels;
using s00pro.Calendar.ViewModels.Data;
using s00pro.Core.Domain.Enums;
using s00pro.Core.Domain.Interfaces;
using s00pro.Core.Domain.Models.Calendar;
using s00pro.Mail.Controls.Android.Calendar;
using s00pro.Presentation.Android;

namespace s00pro.Mail.Android.Views.Calendar;

/// <summary>
/// Tile models and colours from the shared calendar item view model (Android twin of the UIKit and Mac
/// CalendarTileMapper); the texts and colour choice are the shared <see cref="CalendarAgenda"/> rules.
/// </summary>
internal static class CalendarTiles
{
    /// <summary>The event colour (its own, else its calendar's), falling back to the accent.</summary>
    public static Color Fill(Context context, CalendarItemViewModel item)
        => s00proColors.FromHexString(CalendarAgenda.ColorHex(item)) ?? s00proColors.Accent(context);

    public static s00proCalendarTileModel Map(Context context, ICalendarItem item, DateOnly date, CalendarSettings? settings)
    {
        if (item is not CalendarItemViewModel viewModel)
            return new s00proCalendarTileModel(item.Title ?? string.Empty, null, s00proColors.Accent(context), CalendarItemShowAs.Busy, false);
        var period = new TimeRange(date.ToDateTime(TimeOnly.MinValue), date.AddDays(1).ToDateTime(TimeOnly.MinValue));
        string title = settings is null ? viewModel.Title ?? string.Empty : viewModel.GetDisplayTitle(period, settings) ?? string.Empty;
        // "All day" for all-day and spanning items (the agenda rule), not "12:00 AM – 12:00 AM"; TalkBack reads it too.
        string time = CalendarAgenda.TimeText(viewModel, date, settings);
        string detail = string.IsNullOrWhiteSpace(viewModel.Location) ? time : $"{time} · {viewModel.Location}";
        return new s00proCalendarTileModel(title, detail, Fill(context, viewModel), viewModel.CalendarItem.ShowAs, viewModel.IsSelected);
    }
}
