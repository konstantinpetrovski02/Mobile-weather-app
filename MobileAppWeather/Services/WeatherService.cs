using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using MobileAppWeather.Models;

namespace MobileAppWeather.Services
{
    public class WeatherService
    {
        
        public async Task<WeatherData> FetchWeatherAsync(double lat, double lon, string units = "metric")
        {
            var url = $"{Constants.WeatherBaseUrl}?lat={lat}&lon={lon}&units={units}&appid={Constants.ApiKey}";
            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetStringAsync(url);
                return JsonConvert.DeserializeObject<WeatherData>(response);
            }
        }

        public async Task<(double lat, double lon)> GetCoordinatesFromCityNameAsync(string cityName)
        {
            var url = $"{Constants.GeocodeBaseUrl}?q={cityName}&limit=1&appid={Constants.ApiKey}";

            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetStringAsync(url);
                var locations = JsonConvert.DeserializeObject<List<Coordinates>>(response);

                if (locations != null && locations.Count > 0)
                {
                    return (locations[0].Lat, locations[0].Lon);
                }
                throw new Exception($"Unable to find coordinates for {cityName}");
            }
        }
        public async Task<WeatherData> CitySearch(string cityName)
        {
            var (lat, lon) = await GetCoordinatesFromCityNameAsync(cityName);
            return await FetchWeatherAsync(lat, lon);
        }

        public async Task<Forecast> WeekSearch(double lat, double lon, string units="metric")
        {
            var url = $"{Constants.WeeklyBaseUrl}?lat={lat}&lon={lon}&units={units}&appid={Constants.ApiKey}";
            using (var httpClient = new HttpClient())
            {
                var response = await httpClient.GetStringAsync(url);
                return JsonConvert.DeserializeObject<Forecast>(response);
            }
        }

        public async Task<Forecast> FetchWeekly(string cityName)
        {
            try
            {
                var (lat, lon) = await GetCoordinatesFromCityNameAsync(cityName);
                var forecast = await WeekSearch(lat, lon);
                return forecast;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        private async void FetchWeatherForecastAsync(string cityName)
        {
            try
            {
                var (lat, lon) = await GetCoordinatesFromCityNameAsync(cityName);
                var weatherData = await FetchWeatherAsync(lat, lon);
               
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

}