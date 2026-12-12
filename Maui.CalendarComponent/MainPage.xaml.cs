using System;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Maui.CalendarComponent.Components;

namespace Maui.CalendarComponent
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            Calendar.Date = DateTime.Today;

            PickerFirstDayOfWeek.ItemsSource = Enum.GetValues(typeof(DayOfWeek));
            PickerFirstDayOfWeek.SelectedItem = Calendar.FirstDayOfWeek;

            PickerSelectionMode.ItemsSource = Enum.GetValues(typeof(CalendarSelectionMode));
            PickerSelectionMode.SelectedItem = Calendar.SelectionMode;
        }

        private void Calendar_OnDayUpdated(object sender, CalendarDayAddedEventArgs e)
        {
            e.CalendarDay.ControlTemplate = Resources["CalendarDayControlTemplate"] as ControlTemplate;

            if (e.CalendarDay.Date.DayOfWeek == DayOfWeek.Saturday ||
                e.CalendarDay.Date.DayOfWeek == DayOfWeek.Sunday)
            {
                e.CalendarDay.ControlTemplate = Resources["CalendarDayControlTemplateWeekend"] as ControlTemplate;
            }

            if (e.CalendarDay.Date.Day == 3 ||
                e.CalendarDay.Date.Day == 10)
            {
                e.CalendarDay.IsSelectable = false;
            }
            else
            {
                e.CalendarDay.IsSelectable = true;
            }

            if (e.CalendarDay.Date.Day == 5 ||
                e.CalendarDay.Date.Day == 16)
            {
                var day = e.CalendarDay.BindingContext as Day;

                if (day == null)
                {
                    day = new Day
                    {
                        HasAppointments = true
                    };

                    e.CalendarDay.BindingContext = day;
                }

                day.HasAppointments = true;
            }
            else
            {
                var day = e.CalendarDay.BindingContext as Day;

                if (day != null)
                {
                    day.HasAppointments = false;
                }
            }

            if (e.CalendarDay.Date.Month != Calendar.Date.Month)
            {
                e.CalendarDay.IsSelectable = false;
                e.CalendarDay.ControlTemplate =
                    Resources["CalendarDayFromOtherMonthControlTemplate"] as ControlTemplate;
            }
        }

        private void ButtonPreviousMonth_OnClicked(object sender, EventArgs e)
        {
            Calendar.Date = Calendar.Date.AddMonths(-1);
        }

        private void ButtonNextMonth_OnClicked(object sender, EventArgs e)
        {
            Calendar.Date = Calendar.Date.AddMonths(1);
        }

        private async void Calendar_OnDayTapped(object sender, CalendarDayTappedEventArgs e)
        {
            // await DisplayAlert(title: "", message: "You clicked on: " + e.CalendarDay.Date, cancel: "ok");
        }

        private void CheckBoxShowWeekends_OnCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            // MAUI's Picker keeps SelectedIndex when ItemsSource is replaced (before the migration it was reset),
            // which would push a different day into the TwoWay-bound Calendar.FirstDayOfWeek.
            var firstDayOfWeek = Calendar.FirstDayOfWeek;

            if (CheckBoxShowWeekends.IsChecked)
            {
                PickerFirstDayOfWeek.ItemsSource = Enum.GetValues(typeof(DayOfWeek));
            }
            else
            {
                var values = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>().ToList();
                values.Remove(DayOfWeek.Saturday);
                values.Remove(DayOfWeek.Sunday);

                PickerFirstDayOfWeek.ItemsSource = values;
            }

            PickerFirstDayOfWeek.SelectedItem = firstDayOfWeek;
        }
    }

    public class Day : INotifyPropertyChanged
    {
        private bool _hasAppointments;

        public bool HasAppointments
        {
            get => _hasAppointments;
            set
            {
                _hasAppointments = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}