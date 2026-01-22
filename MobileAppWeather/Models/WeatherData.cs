using Newtonsoft.Json;
using System.Collections.Generic;

namespace MobileAppWeather.Models
{
    public class WeatherData
    {


        [JsonProperty("weather")]
        public List<WeatherDescription> Weather { get; set; }

        [JsonProperty("main")]
        public MainData Main { get; set; }

        [JsonProperty("wind")]
        public Wind Wind { get; set; }

        [JsonProperty("clouds")]
        public Clouds Clouds { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class Coordinates
    {
        [JsonProperty("lon")]
        public double Lon { get; set; }

        [JsonProperty("lat")]
        public double Lat { get; set; }
    }

    public class Wind
    {
        [JsonProperty("speed")]
        public double Speed { get; set; }

        [JsonProperty("deg")]
        public int Deg { get; set; }
    }

    public class Clouds
    {
        [JsonProperty("all")]
        public int All { get; set; }
    }

    public class MainData
    {
        [JsonProperty("temp")]
        public double Temp { get; set; }

        [JsonProperty("feels_like")]
        public double FeelsLike { get; set; }

        [JsonProperty("temp_min")]
        public double TempMin { get; set; }

        [JsonProperty("temp_max")]
        public double TempMax { get; set; }

        [JsonProperty("pressure")]
        public int Pressure { get; set; }

        [JsonProperty("humidity")]
        public int Humidity { get; set; }
    }

    public class WeatherDescription
    {
        [JsonProperty("main")]
        public string Main { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("icon")]
        public string Icon { get; set; }
    }

    public class Forecast
    {
        [JsonProperty("list")]
        public List<ForecastItem> List { get; set; }

        [JsonProperty("city")]
        public CityInfo City { get; set; }
    }

    public class ForecastItem
    {
        [JsonProperty("dt")]
        public long Dt { get; set; } // Unix timestamp

        
        [JsonProperty("main")]
        public MainData Main { get; set; }

        [JsonProperty("weather")]
        public List<WeatherDescription> Weather { get; set; }

        [JsonProperty("wind")]
        public Wind Wind { get; set; }

        [JsonProperty("clouds")]
        public Clouds Clouds { get; set; }

        [JsonProperty("visibility")]
        public int Visibility { get; set; }

        [JsonProperty("pop")]
        public double Pop { get; set; }

        
        public string DateFormatted
        {
            get
            { 
                var dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(Dt);
                var dateTime = dateTimeOffset.LocalDateTime;

                // Data format
                return dateTime.ToString("dddd, dd MMMM");
            }
        }
    }

    public class CityInfo
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("coord")]
        public Coordinates Coord { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }
    }
}