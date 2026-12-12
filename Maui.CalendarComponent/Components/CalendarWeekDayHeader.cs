using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace Maui.CalendarComponent.Components
{
    public class CalendarWeekDayHeader : TemplatedView
    {
        public DayOfWeek DayOfWeek
        {
            get;
        }
        
        public CalendarWeekDayHeader(DayOfWeek dayOfWeek)
        {
            DayOfWeek = dayOfWeek;
        }
    }
}