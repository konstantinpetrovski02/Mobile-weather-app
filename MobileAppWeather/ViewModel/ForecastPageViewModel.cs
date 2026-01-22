using MobileAppWeather.Services;
using MobileAppWeather.Models;
using System.Collections.ObjectModel;

namespace MobileAppWeather.ViewModel
{
    public class ForecastPageViewModel
    {
        public ObservableCollection<ForecastItem> WeeklyForecast { get; set; } = new ObservableCollection<ForecastItem>();
        private readonly WeatherService _weatherService;
        public string Location { get; set; }

        public ForecastPageViewModel(WeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        public async Task FetchWeeklyForecast()
        {
            Console.WriteLine($"Navigating to forecast with location: {Location}");
            var forecast = await _weatherService.FetchWeekly(Location);
            if (forecast != null && forecast.List != null)
            {
                var groupedData = forecast.List
                    .GroupBy(
                        item => DateTimeOffset.FromUnixTimeSeconds(item.Dt).Date,
                        (key, items) => new ForecastItem
                        {
                            Dt = items.First().Dt,
                            Main = new MainData
                            {
                                Temp = items.Average(item => item.Main.Temp),
                                TempMin = items.Min(item => item.Main.TempMin),
                                TempMax = items.Max(item => item.Main.TempMax),
                            },
                            Weather = items.SelectMany(item => item.Weather)
                                           .GroupBy(weather => weather.Main)
                                           .OrderByDescending(g => g.Count())
                                           .First()
                                           .ToList(),
                        })
                    .ToList();

                WeeklyForecast.Clear();
                foreach (var item in groupedData)
                {
                    WeeklyForecast.Add(item);
                }
            }
        }
    }
}
