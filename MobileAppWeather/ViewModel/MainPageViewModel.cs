using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MobileAppWeather.Services;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;
using MobileAppWeather.View;

namespace MobileAppWeather.ViewModel
{
    public class MainPageViewModel
    {
        public string Location { get; set; }
        public string CityName { get; set; }
        public string CurrentWeather { get; set; }
        private readonly WeatherService _weatherService;
        private readonly IServiceProvider _serviceProvider;

        public ICommand FetchLocationCommand { get; }
        public ICommand SearchWeatherCommand { get; }
        public ICommand NavigateToForecastCommand { get; }
        public ICommand NavigateToSettingsCommand { get; }

        public MainPageViewModel(WeatherService weatherService, IServiceProvider serviceProvider)
        {
            _weatherService = weatherService;
            _serviceProvider = serviceProvider;

            FetchLocationCommand = new Command(async () => await FetchLocationAsync());
            SearchWeatherCommand = new Command(async () => await SearchWeatherAsync());
            NavigateToForecastCommand = new Command(async () => await NavigateToForecastAsync());
            NavigateToSettingsCommand = new Command(async () => await NavigateToSettingsAsync());
        }

        public async Task FetchLocationAsync()
        {
            try
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium);
                var location = await Geolocation.GetLocationAsync(request);

                if (location != null)
                {
                    Location = $"{location.Latitude}, {location.Longitude}";
                }
                else
                {
                    throw new Exception("Location not found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching location: {ex.Message}");
                throw;
            }
        }

        private async Task SearchWeatherAsync()
        {
            if (!string.IsNullOrWhiteSpace(Location))
            {
                var locationParts = Location.Split(',');
                if (locationParts.Length == 2 && double.TryParse(locationParts[0], out double lat) && double.TryParse(locationParts[1], out double lon))
                {
                    var weatherData = await _weatherService.FetchWeatherAsync(lat, lon);
                    CurrentWeather = weatherData != null ? $"{weatherData.Main.Temp} °C" : "N/A";
                }
            }
        }

        public async Task FetchAndSetWeatherAsync()
        {
            if (!string.IsNullOrWhiteSpace(Location))
            {
                var locationParts = Location.Split(',');
                if (locationParts.Length == 2 && double.TryParse(locationParts[0], out double lat) && double.TryParse(locationParts[1], out double lon))
                {
                    var weatherData = await _weatherService.FetchWeatherAsync(lat, lon);
                    CurrentWeather = weatherData != null ? $"{weatherData.Main.Temp} °C" : "N/A";
                    Location = $"{weatherData.Name}";

                }
                else
                {
                    CurrentWeather = "N/A";
                }
            }
        }

        private async Task NavigateToForecastAsync()
        {
            var viewModel = _serviceProvider.GetService<ForecastPageViewModel>();
            if (viewModel != null)
            {
                viewModel.Location = this.CityName;
                await viewModel.FetchWeeklyForecast();
                var forecastPage = new ForecastPage(viewModel);
                await Application.Current.MainPage.Navigation.PushAsync(forecastPage);
            }
        }

        private async Task NavigateToSettingsAsync()
        {
            var viewModel = _serviceProvider.GetService<SettingsPageViewModel>();
            if (viewModel != null)
            {
                var settingsPage = new SettingsPage(viewModel);
                await Application.Current.MainPage.Navigation.PushAsync(settingsPage);
            }
        }
    }
}
