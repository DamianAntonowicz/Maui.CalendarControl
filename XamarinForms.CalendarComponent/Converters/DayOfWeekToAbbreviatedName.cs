using System;
using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace XamarinForms.CalendarComponent.Converters
{
    public class DayOfWeekToAbbreviatedName : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var dayOfWeek = (DayOfWeek) value;
            var abbreviatedDayName = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames[(int) dayOfWeek];

            return abbreviatedDayName;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}