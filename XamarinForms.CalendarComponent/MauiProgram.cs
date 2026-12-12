using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

namespace XamarinForms.CalendarComponent
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>();

            return builder.Build();
        }
    }
}
