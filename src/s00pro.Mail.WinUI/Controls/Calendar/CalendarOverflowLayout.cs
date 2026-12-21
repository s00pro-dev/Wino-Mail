using System;
using System.Collections.Generic;
using s00pro.Calendar.ViewModels.Data;

namespace s00pro.Calendar.Controls;

internal readonly record struct CalendarOverflowLayout(DateOnly Date, int Column, List<CalendarItemViewModel> HiddenItems, LayoutRect Bounds);
