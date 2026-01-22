
using MobileAppWeather.ViewModel;
using MobileAppWeather.Services;
using MobileAppWeather.Models;
using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MobileAppWeather.View
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

        private async void OnConfirmButtonClicked(object sender, EventArgs e)
        {
            string location = locationEntry.Text;
            if (string.IsNullOrWhiteSpace(location))
            {
                return;
            }

            try
            {
                var weatherService = new WeatherService();
                var weatherData = await weatherService.CitySearch(location);
                if (weatherData != null && weatherData.Weather.Any())
                {
                    lblCurrentWeather.Text = $"{weatherData.Main.Temp} °C";
                }
                else
                {
                    lblCurrentWeather.Text = "N/A";
                }

                if (BindingContext is MainPageViewModel viewModel)
                {
                    viewModel.CityName = location;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private async void OnFetchLocationClicked(object sender, EventArgs e)
        {
            if (BindingContext is MainPageViewModel viewModel)
            {
                try
                {
                    await viewModel.FetchLocationAsync();
                    await viewModel.FetchAndSetWeatherAsync();

                    lblCurrentWeather.Text = viewModel.CurrentWeather;
                    locationEntry.Text = viewModel.Location;
                    viewModel.CityName = viewModel.Location;
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
                }
            }
        }
    }
}
