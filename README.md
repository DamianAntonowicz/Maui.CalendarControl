# Calendar control for .NET MAUI (formerly Xamarin.Forms)

This repository contains Calendar control with following features:
- customizing specific day with ControlTemplate
- customizing week day header with ControlTemplate
- single or multi select of days
- show / hide days from other months
- show / hide weekends
- select first day of a week

## Requirements

The solution targets **.NET 11** and **.NET MAUI** (`net11.0-android`, `net11.0-ios`).
It was migrated from Xamarin.Forms 5; the control's API and behaviour are unchanged.

- .NET SDK 11.0.100+ (pinned via `global.json`)
- `dotnet workload install maui`
- Android: Android SDK platform 37 (`dotnet build -t:InstallAndroidDependencies -f net11.0-android`)
- iOS: Xcode 27.2 (required by .NET 11 for iOS)

```bash
dotnet build XamarinForms.CalendarComponent/XamarinForms.CalendarComponent.csproj -t:Run -f net11.0-android
dotnet test --project XamarinForms.CalendarComponent.Tests/XamarinForms.CalendarComponent.Tests.csproj
```

## Code

```xml
<components:Calendar x:Name="Calendar"
                     DayUpdated="Calendar_OnDayUpdated"
                     DayTapped="Calendar_OnDayTapped"
                     Date="01/01/21"
                     ShowWeekends="True"
                     ShowDaysFromOtherMonths="True"
                     FirstDayOfWeek="Sunday"
                     SelectionMode="SingleSelect"
                     DayControlTemplate="{StaticResource CalendarDayControlTemplate}"
                     WeekDayHeaderControlTemplate="{StaticResource CalendarWeekDayHeaderControlTemplate}"/>
```

## Screenshots

### iOS

![iOS](docs/iOS_2.png)
![iOS](docs/iOS_1.png)

### Android

![iOS](docs/Android_2.png)
![iOS](docs/Android_1.png)
