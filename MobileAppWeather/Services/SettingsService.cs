using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MobileAppWeather.Services
{
    public class SettingsService
    {
        private readonly IConfiguration _configuration;

        public SettingsService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetTheme()
        {
            return Preferences.Get("Theme", "Light");
        }

        public void SetTheme(string theme)
        {
            Preferences.Set("Theme", theme);
        }

        public string GetUnitSystem()
        {
            return Preferences.Get("UnitSystem", "Metric");
        }

        public void SetUnitSystem(string unitSystem)
        {
            Preferences.Set("UnitSystem", unitSystem);
        }
    }
}
