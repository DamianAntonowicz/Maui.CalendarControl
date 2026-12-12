using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Xunit;
using XamarinForms.CalendarComponent.Components;
using XamarinForms.CalendarComponent.Converters;
using Calendar = XamarinForms.CalendarComponent.Components.Calendar;
#if XF
using Xamarin.Forms;
#else
using Microsoft.Maui;
using Microsoft.Maui.Controls;
#endif

namespace XamarinForms.CalendarComponent.Tests
{
    /// <summary>
    /// Behavioural tests for the Calendar control. The same file is compiled against the
    /// migrated .NET MAUI control and (with the XF define) against the original
    /// Xamarin.Forms control, so both implementations must produce identical results.
    /// </summary>
    [Collection(nameof(UiCollection))]
    public class CalendarBehaviorTests
    {
        private static readonly DateTime January2021 = new DateTime(2021, 1, 1);

        public CalendarBehaviorTests()
        {
            TestPlatform.Init();
            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
        }

        private static Calendar CreateCalendar(
            DateTime? date = null,
            DayOfWeek firstDayOfWeek = DayOfWeek.Monday,
            bool showWeekends = true,
            bool showDaysFromOtherMonths = true,
            CalendarSelectionMode selectionMode = CalendarSelectionMode.SingleSelect,
            EventHandler<CalendarDayAddedEventArgs> dayUpdated = null)
        {
            var calendar = new Calendar
            {
                WeekDayHeaderControlTemplate = new ControlTemplate(() => new Label()),
                DayControlTemplate = new ControlTemplate(() => new Label()),
            };

            if (dayUpdated != null)
            {
                calendar.DayUpdated += dayUpdated;
            }

            calendar.Date = date ?? January2021;
            calendar.ShowWeekends = showWeekends;
            calendar.ShowDaysFromOtherMonths = showDaysFromOtherMonths;
            calendar.FirstDayOfWeek = firstDayOfWeek;
            calendar.SelectionMode = selectionMode;

            return calendar;
        }

        private static Grid DaysGrid(Calendar calendar) => calendar.FindByName<Grid>("GridDays");

        private static Grid HeadersGrid(Calendar calendar) => calendar.FindByName<Grid>("GridWeekDayHeaders");

        private static List<CalendarDay> AllDays(Calendar calendar) =>
            DaysGrid(calendar).Children.OfType<CalendarDay>().ToList();

        private static List<CalendarDay> ShownDays(Calendar calendar) =>
            AllDays(calendar).Where(x => x.IsVisible && x.Opacity > 0).OrderBy(x => x.Date).ToList();

        private static CalendarDay DayAt(Calendar calendar, DateTime date) =>
            AllDays(calendar).Single(x => x.Date == date && x.IsVisible && x.Opacity > 0);

        private static List<DayOfWeek> HeaderDays(Calendar calendar) =>
            HeadersGrid(calendar).Children.OfType<CalendarWeekDayHeader>()
                .OrderBy(x => Grid.GetColumn(x))
                .Select(x => x.DayOfWeek)
                .ToList();

        private static void Tap(Calendar calendar, CalendarDay day)
        {
            var method = typeof(Calendar).GetMethod("CalendarDay_OnTapped", BindingFlags.Instance | BindingFlags.NonPublic);
            method.Invoke(calendar, new object[] { day, EventArgs.Empty });
        }

        [Fact]
        public void Defaults_MatchOriginalControl()
        {
            var calendar = new Calendar();

            Assert.True(calendar.ShowWeekends);
            Assert.True(calendar.ShowDaysFromOtherMonths);
            Assert.Equal(DayOfWeek.Monday, calendar.FirstDayOfWeek);
            Assert.Equal(CalendarSelectionMode.SingleSelect, calendar.SelectionMode);
            Assert.Empty(calendar.SelectedDays);
        }

        [Fact]
        public void January2021_MondayFirst_LaysOutFiveWeeksWithOtherMonthDays()
        {
            var calendar = CreateCalendar();

            Assert.Equal(5, DaysGrid(calendar).RowDefinitions.Count);

            var shown = ShownDays(calendar);
            Assert.Equal(35, shown.Count);
            Assert.Equal(new DateTime(2020, 12, 28), shown.First().Date);
            Assert.Equal(new DateTime(2021, 1, 31), shown.Last().Date);

            var firstOfJanuary = DayAt(calendar, January2021);
            Assert.Equal(0, Grid.GetRow(firstOfJanuary));
            Assert.Equal(4, Grid.GetColumn(firstOfJanuary)); // Friday in a Monday-first week
        }

        [Fact]
        public void WeekDayHeaders_FollowFirstDayOfWeek()
        {
            var calendar = CreateCalendar();

            Assert.Equal(
                new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday },
                HeaderDays(calendar));

            calendar.FirstDayOfWeek = DayOfWeek.Sunday;

            Assert.Equal(
                new[] { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday },
                HeaderDays(calendar));
            Assert.All(HeadersGrid(calendar).Children.OfType<CalendarWeekDayHeader>(),
                h => Assert.Same(calendar.WeekDayHeaderControlTemplate, h.ControlTemplate));
        }

        [Fact]
        public void FirstDayOfWeekSunday_January2021_NeedsSixWeeks()
        {
            var calendar = CreateCalendar(firstDayOfWeek: DayOfWeek.Sunday);

            Assert.Equal(6, DaysGrid(calendar).RowDefinitions.Count);

            var shown = ShownDays(calendar);
            Assert.Equal(new DateTime(2020, 12, 27), shown.First().Date);
            Assert.Equal(new DateTime(2021, 2, 6), shown.Last().Date);
            Assert.Equal(5, Grid.GetColumn(DayAt(calendar, January2021)));
        }

        [Fact]
        public void ChangingMonth_RebuildsGrid()
        {
            var calendar = CreateCalendar();

            calendar.Date = new DateTime(2021, 2, 1); // Feb 2021 starts on Monday, 28 days

            Assert.Equal(4, DaysGrid(calendar).RowDefinitions.Count);
            var shown = ShownDays(calendar);
            Assert.Equal(28, shown.Count);
            Assert.Equal(new DateTime(2021, 2, 1), shown.First().Date);
            Assert.Equal(new DateTime(2021, 2, 28), shown.Last().Date);

            calendar.Date = new DateTime(2021, 5, 1); // May 2021 starts on Saturday, needs 6 weeks

            Assert.Equal(6, DaysGrid(calendar).RowDefinitions.Count);
            shown = ShownDays(calendar);
            Assert.Equal(new DateTime(2021, 4, 26), shown.First().Date);
            Assert.Equal(new DateTime(2021, 6, 6), shown.Last().Date);
        }

        [Fact]
        public void HidingDaysFromOtherMonths_KeepsOnlyCurrentMonthVisible()
        {
            var calendar = CreateCalendar(showDaysFromOtherMonths: false);

            var shown = ShownDays(calendar);
            Assert.Equal(31, shown.Count);
            Assert.All(shown, d => Assert.Equal(1, d.Date.Month));

            calendar.ShowDaysFromOtherMonths = true;

            Assert.Equal(35, ShownDays(calendar).Count);
        }

        [Fact]
        public void HidingWeekends_CollapsesWeekendColumnsAndHeaders()
        {
            var calendar = CreateCalendar();

            calendar.ShowWeekends = false;

            Assert.Equal(
                new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday },
                HeaderDays(calendar));

            foreach (var grid in new[] { DaysGrid(calendar), HeadersGrid(calendar) })
            {
                Assert.Equal(0, grid.ColumnDefinitions[5].Width.Value);
                Assert.Equal(0, grid.ColumnDefinitions[6].Width.Value);
            }

            // Columns 5 and 6 have zero width, so only columns 0-4 are on screen.
            var onScreen = ShownDays(calendar).Where(d => Grid.GetColumn(d) <= 4).ToList();
            Assert.DoesNotContain(onScreen, d => d.Date.DayOfWeek == DayOfWeek.Saturday || d.Date.DayOfWeek == DayOfWeek.Sunday);
            Assert.Equal(21, onScreen.Count(d => d.Date.Month == 1));
            Assert.All(onScreen, d => Assert.Equal((int)d.Date.DayOfWeek - 1, Grid.GetColumn(d)));

            calendar.ShowWeekends = true;

            Assert.Equal(7, HeaderDays(calendar).Count);
            Assert.True(DaysGrid(calendar).ColumnDefinitions[5].Width.IsStar);
            Assert.True(DaysGrid(calendar).ColumnDefinitions[6].Width.IsStar);
        }

        [Fact]
        public void HidingWeekends_WhenWeekStartsOnWeekend_ResetsFirstDayToMonday()
        {
            var calendar = CreateCalendar(firstDayOfWeek: DayOfWeek.Sunday);

            calendar.ShowWeekends = false;

            Assert.Equal(DayOfWeek.Monday, calendar.FirstDayOfWeek);
            Assert.Equal(DayOfWeek.Monday, HeaderDays(calendar).First());
        }

        [Fact]
        public void SingleSelect_TapSelectsOnlyTappedDay()
        {
            var calendar = CreateCalendar();
            var tapped = new List<DateTime>();
            calendar.DayTapped += (s, e) => tapped.Add(e.CalendarDay.Date);

            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 4)));
            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 6)));

            Assert.Equal(new[] { new DateTime(2021, 1, 6) }, calendar.SelectedDays);
            Assert.True(DayAt(calendar, new DateTime(2021, 1, 6)).IsSelected);
            Assert.False(DayAt(calendar, new DateTime(2021, 1, 4)).IsSelected);
            Assert.Equal(new[] { new DateTime(2021, 1, 4), new DateTime(2021, 1, 6) }, tapped);
        }

        [Fact]
        public void MultiSelect_TapTogglesDays()
        {
            var calendar = CreateCalendar(selectionMode: CalendarSelectionMode.MultiSelect);

            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 4)));
            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 6)));
            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 8)));

            Assert.Equal(
                new[] { new DateTime(2021, 1, 4), new DateTime(2021, 1, 6), new DateTime(2021, 1, 8) },
                calendar.SelectedDays);

            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 6)));

            Assert.Equal(new[] { new DateTime(2021, 1, 4), new DateTime(2021, 1, 8) }, calendar.SelectedDays);
            Assert.False(DayAt(calendar, new DateTime(2021, 1, 6)).IsSelected);
            Assert.True(DayAt(calendar, new DateTime(2021, 1, 8)).IsSelected);
        }

        [Fact]
        public void NonSelectableDay_IsNotSelectedButTapIsReported()
        {
            var calendar = CreateCalendar();
            var day = DayAt(calendar, new DateTime(2021, 1, 10));
            day.IsSelectable = false;
            CalendarDay reported = null;
            calendar.DayTapped += (s, e) => reported = e.CalendarDay;

            Tap(calendar, day);

            Assert.Empty(calendar.SelectedDays);
            Assert.False(day.IsSelected);
            Assert.Same(day, reported);
        }

        [Fact]
        public void SelectedDays_SurviveMonthNavigation()
        {
            var calendar = CreateCalendar(selectionMode: CalendarSelectionMode.MultiSelect);
            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 4)));

            calendar.Date = new DateTime(2021, 2, 1);
            Assert.DoesNotContain(AllDays(calendar), d => d.IsSelected);

            calendar.Date = January2021;
            Assert.True(DayAt(calendar, new DateTime(2021, 1, 4)).IsSelected);
        }

        [Fact]
        public void SettingSelectedDays_SelectsMatchingDays()
        {
            var calendar = CreateCalendar(selectionMode: CalendarSelectionMode.MultiSelect);

            calendar.SelectedDays = new List<DateTime> { new DateTime(2021, 1, 12), new DateTime(2021, 1, 20) }.AsReadOnly();

            Assert.Equal(
                new[] { new DateTime(2021, 1, 12), new DateTime(2021, 1, 20) },
                AllDays(calendar).Where(d => d.IsSelected).Select(d => d.Date).OrderBy(d => d));
        }

        [Fact]
        public void SingleSelect_RejectsMultipleSelectedDays()
        {
            var calendar = CreateCalendar();

            Assert.Throws<InvalidOperationException>(() =>
                calendar.SelectedDays = new List<DateTime> { new DateTime(2021, 1, 12), new DateTime(2021, 1, 20) }.AsReadOnly());
        }

        [Fact]
        public void ChangingSelectionMode_ClearsSelection()
        {
            var calendar = CreateCalendar();
            Tap(calendar, DayAt(calendar, new DateTime(2021, 1, 4)));

            calendar.SelectionMode = CalendarSelectionMode.MultiSelect;

            Assert.Empty(calendar.SelectedDays);
            Assert.DoesNotContain(AllDays(calendar), d => d.IsSelected);
        }

        [Fact]
        public void DayUpdated_IsRaisedForEveryShownDay_AndCanCustomizeIt()
        {
            var updated = new List<DateTime>();
            var weekendTemplate = new ControlTemplate(() => new Label());

            var calendar = CreateCalendar(
                showDaysFromOtherMonths: false,
                dayUpdated: (s, e) =>
                {
                    updated.Add(e.CalendarDay.Date);
                    if (e.CalendarDay.Date.DayOfWeek == DayOfWeek.Saturday)
                    {
                        e.CalendarDay.ControlTemplate = weekendTemplate;
                    }
                    e.CalendarDay.IsSelectable = e.CalendarDay.Date.Day != 3;
                });

            updated.Clear();
            calendar.Date = new DateTime(2021, 3, 1);

            Assert.Equal(Enumerable.Range(1, 31).Select(d => new DateTime(2021, 3, d)), updated.OrderBy(d => d));
            Assert.Same(weekendTemplate, DayAt(calendar, new DateTime(2021, 3, 6)).ControlTemplate);
            Assert.Same(calendar.DayControlTemplate, DayAt(calendar, new DateTime(2021, 3, 5)).ControlTemplate);
            Assert.False(DayAt(calendar, new DateTime(2021, 3, 3)).IsSelectable);

            Tap(calendar, DayAt(calendar, new DateTime(2021, 3, 3)));
            Assert.Empty(calendar.SelectedDays);
        }

        [Fact]
        public void Converters_FormatDayAndWeekDay()
        {
            var day = new DateTimeToDayConverter().Convert(new DateTime(2021, 1, 7), typeof(string), null, CultureInfo.InvariantCulture);
            var weekDay = new DayOfWeekToAbbreviatedName().Convert(DayOfWeek.Wednesday, typeof(string), null, CultureInfo.InvariantCulture);

            Assert.Equal("7", day);
            Assert.Equal("Wed", weekDay);
            Assert.Null(new DateTimeToDayConverter().Convert(null, typeof(string), null, CultureInfo.InvariantCulture));
        }

        [Theory]
        [InlineData(2021, 1, DayOfWeek.Monday, 5)]
        [InlineData(2021, 1, DayOfWeek.Sunday, 6)]
        [InlineData(2021, 2, DayOfWeek.Monday, 4)]
        [InlineData(2021, 5, DayOfWeek.Monday, 6)]
        [InlineData(2024, 2, DayOfWeek.Sunday, 5)]
        public void WeeksInMonth(int year, int month, DayOfWeek firstDayOfWeek, int expected)
        {
            Assert.Equal(expected, new DateTime(year, month, 1).WeeksInMonth(firstDayOfWeek));
        }

        [Fact]
        public void DayOfWeekExtensions()
        {
            Assert.Equal(DayOfWeek.Sunday, DayOfWeek.Saturday.NextOrFirst());
            Assert.Equal(DayOfWeek.Saturday, DayOfWeek.Sunday.PreviousOrFirst());
            Assert.Equal(5, new DateTime(2021, 1, 1).DayOfWeek(DayOfWeek.Monday, includeWeekends: true));
            Assert.Equal(1, new DateTime(2021, 1, 4).DayOfWeek(DayOfWeek.Monday, includeWeekends: false));
            Assert.Equal(3, new DateTime(2021, 1, 15).WeekOfMonth(DayOfWeek.Monday));
        }
    }

    [CollectionDefinition(nameof(UiCollection), DisableParallelization = true)]
    public class UiCollection
    {
    }
}
