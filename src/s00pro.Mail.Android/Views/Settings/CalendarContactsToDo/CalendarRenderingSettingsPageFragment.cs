using Android.Graphics.Drawables;
using Android.Text;
using Android.Views;
using Android.Widget;
using s00pro.Calendar.ViewModels;
using s00pro.Core.Domain;
using s00pro.Core.Domain.Enums;
using s00pro.Mail.Controls.Android.Settings;
using s00pro.Presentation.Android;
using View = Android.Views.View;

namespace s00pro.Mail.Android.Views.Settings.CalendarContactsToDo;

/// <summary>
/// Calendar rendering: first day of the week, working days and hours, hour height, time format and the day header
/// date format with live previews (Windows CalendarRenderingSettingsPage, iOS
/// CalendarRenderingSettingsPageViewController). On phone width every pop-up, picker and field sits under its card text.
/// </summary>
public sealed class CalendarRenderingSettingsPageFragment : SettingsPageFragment<CalendarRenderingSettingsPageViewModel>
{
    protected override void BuildPage()
    {
        var vm = VM;
        var context = Ctx;
        var days = vm.DayNames.ToList();

        var firstDay = StackedCard(Translator.CalendarSettings_FirstDayOfWeek_Header, Translator.CalendarSettings_FirstDayOfWeek_Description, s00proIconGlyph.Calendar,
            Row(Bind.PopUp(vm, days, nameof(vm.SelectedFirstDayOfWeekIndex), s => s.SelectedFirstDayOfWeekIndex, (s, v) => s.SelectedFirstDayOfWeekIndex = v)));

        static bool WorkingOn(CalendarRenderingSettingsPageViewModel s) => s.IsWorkingHoursEnabled;
        var working = Expander(Translator.CalendarSettings_WorkingDays_Header, Translator.CalendarSettings_WorkingDays_Description, s00proIconGlyph.CalendarWorkWeek, null,
            Card(Translator.CalendarSettings_HighlightWorkingHours_Label, null, s00proIconGlyph.None,
                Bind.Switch(vm, nameof(vm.IsWorkingHoursEnabled), WorkingOn, (s, v) => s.IsWorkingHoursEnabled = v, Translator.CalendarSettings_HighlightWorkingHours_Label)),
            Bind.Enabled(StackedCard(Translator.CalendarSettings_WorkingDays_From, null, s00proIconGlyph.None, DayAndTime(
                    Bind.PopUp(vm, days, nameof(vm.WorkingDayStartIndex), s => s.WorkingDayStartIndex, (s, v) => s.WorkingDayStartIndex = v),
                    Bind.TimePicker(vm, nameof(vm.WorkingHourStart), s => s.WorkingHourStart, (s, v) => s.WorkingHourStart = v, Translator.CalendarSettings_WorkingDays_From))),
                vm, nameof(vm.IsWorkingHoursEnabled), WorkingOn),
            Bind.Enabled(StackedCard(Translator.CalendarSettings_WorkingDays_To, null, s00proIconGlyph.None, DayAndTime(
                    Bind.PopUp(vm, days, nameof(vm.WorkingDayEndIndex), s => s.WorkingDayEndIndex, (s, v) => s.WorkingDayEndIndex = v),
                    Bind.TimePicker(vm, nameof(vm.WorkingHourEnd), s => s.WorkingHourEnd, (s, v) => s.WorkingHourEnd = v, Translator.CalendarSettings_WorkingDays_To))),
                vm, nameof(vm.IsWorkingHoursEnabled), WorkingOn));

        // Hour height: slider in steps of 5 plus the Windows sample cell that grows with the value.
        var slider = Bind.Slider(vm, nameof(vm.CellHourHeight), s => s.CellHourHeight, (s, v) => s.CellHourHeight = Math.Round(v / 5) * 5, 40, 120, 5,
            Translator.CalendarSettings_HourHeight_Header);
        var sample = new FrameLayout(Ctx);
        var outline = new GradientDrawable();
        outline.SetColor(global::Android.Graphics.Color.Transparent);
        outline.SetStroke(s00proTokens.Px(Ctx, Resource.Dimension.s00pro_space_hairline), s00proColors.SecondaryText(Ctx));
        outline.SetCornerRadius(s00proTokens.PxF(Ctx, Resource.Dimension.s00pro_calendar_hour_sample_radius));
        sample.Background = outline;
        var half = new View(Ctx);
        half.SetBackgroundColor(s00proColors.SecondaryText(Ctx));
        sample.AddView(half, new FrameLayout.LayoutParams(ViewGroup.LayoutParams.MatchParent, s00proTokens.Px(Ctx, Resource.Dimension.s00pro_space_hairline), GravityFlags.CenterVertical));
        var sampleLayout = new LinearLayout.LayoutParams(s00proTokens.Px(Ctx, Resource.Dimension.s00pro_calendar_hour_sample_width), ViewGroup.LayoutParams.WrapContent)
        {
            MarginStart = s00proTokens.Px(Ctx, Resource.Dimension.s00pro_space_s)
        };
        var sampleRow = new LinearLayout(Ctx) { Orientation = Orientation.Horizontal };
        sampleRow.SetGravity(GravityFlags.Bottom);
        sampleRow.AddView(Caption("00:00"));
        sampleRow.AddView(sample, sampleLayout);
        // The sample is as tall as the chosen hour height (dp, data from the ViewModel).
        Bind.Bind(vm, nameof(vm.CellHourHeight), s => s.CellHourHeight, value =>
        {
            sampleLayout.Height = (int)Math.Round(Math.Clamp(value, 40, 120) * s00proUnits.Density(context));
            sample.LayoutParameters = sampleLayout;
        });
        var hourHeight = Card(Translator.CalendarSettings_HourHeight_Header, Translator.CalendarSettings_HourHeight_Description);
        hourHeight.BottomContent = Stack(Resource.Dimension.s00pro_space_m, slider, sampleRow);

        var timeFormat = StackedCard(Translator.SettingsTimeFormat_Title, Translator.SettingsTimeFormat_Description, s00proIconGlyph.None, Stack(Resource.Dimension.s00pro_space_s,
            Row(Bind.PopUp(vm, vm.TimeFormatPreferenceOptions, nameof(vm.SelectedTimeFormatPreferenceIndex), s => s.SelectedTimeFormatPreferenceIndex, (s, v) => s.SelectedTimeFormatPreferenceIndex = v)),
            Bind.Label(vm, nameof(vm.TimedHourLabelPreview), s => s.TimedHourLabelPreview, maximumLines: 0)));

        var format = Bind.TextField(vm, nameof(vm.TimedDayHeaderDateFormat), s => s.TimedDayHeaderDateFormat, (s, v) => s.TimedDayHeaderDateFormat = v,
            Translator.CalendarSettings_TimedDayHeaderFormat_Placeholder);
        format.ContentDescription = Translator.CalendarSettings_TimedDayHeaderFormat_Header;
        if (format.EditText is { } field) field.InputType = InputTypes.ClassText | InputTypes.TextFlagNoSuggestions;
        var presets = Bind.PopUp(vm, vm.TimedDayHeaderFormatPresets.ToList(), nameof(vm.SelectedTimedDayHeaderFormatPresetIndex),
            s => s.SelectedTimedDayHeaderFormatPresetIndex, (s, v) => s.SelectedTimedDayHeaderFormatPresetIndex = v);
        var headerFormat = StackedCard(Translator.CalendarSettings_TimedDayHeaderFormat_Header, Translator.CalendarSettings_TimedDayHeaderFormat_Description, s00proIconGlyph.None,
            Stack(Resource.Dimension.s00pro_space_s, format, Row(presets),
                Bind.Label(vm, nameof(vm.TimedDayHeaderFormatPreview), s => s.TimedDayHeaderFormatPreview, maximumLines: 0)));

        var rendering = new s00proSettingsExpander(Ctx, Translator.CalendarSettings_CalendarRendering_Header, Translator.CalendarSettings_CalendarRendering_Description,
            s00proIconGlyph.CalendarSettings, isExpanded: true);
        rendering.Add(hourHeight);
        rendering.Add(timeFormat);
        rendering.Add(headerFormat);

        AddGroup(null, firstDay, working, rendering);
    }

    /// <summary>The day pop-up filling the line with its time picker trailing.</summary>
    private LinearLayout DayAndTime(View day, View time)
    {
        var row = new LinearLayout(Ctx) { Orientation = Orientation.Horizontal };
        row.SetGravity(GravityFlags.CenterVertical);
        row.AddView(day, new LinearLayout.LayoutParams(0, ViewGroup.LayoutParams.WrapContent, 1));
        row.AddView(time, new LinearLayout.LayoutParams(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent) { MarginStart = s00proTokens.Px(Ctx, Resource.Dimension.s00pro_space_s) });
        return row;
    }
}
