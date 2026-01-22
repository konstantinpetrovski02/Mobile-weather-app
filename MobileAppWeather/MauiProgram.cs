using Microsoft.Extensions.Configuration;
using MobileAppWeather.Services;
using Microsoft.Maui.LifecycleEvents;
using System.Reflection;
using MobileAppWeather.ViewModel;
using MobileAppWeather.View;

namespace MobileAppWeather
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.Services.AddSingleton<WeatherService>();
            builder.Services.AddSingleton<SettingsService>();
            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<ForecastPageViewModel>();
            builder.Services.AddTransient<SettingsPageViewModel>();

            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("MobileAppWeather.appsettings.json");

            var config = new ConfigurationBuilder()
                .AddJsonStream(stream)
                .Build();
            builder.Configuration.AddConfiguration(config);


            builder
                .UseMauiApp<App>();
            // Add services, view models, etc. here without platform-specific lifecycle events

            return builder.Build();
        }
    }
}
 