using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MobileAppWeather.Services;

namespace MobileAppWeather.ViewModel
{
    public class SettingsPageViewModel
    {
        public SettingsService SettingsService { get; }

        private readonly SettingsService _settingsService;
        public bool IsDarkTheme { get; set; }
        public bool IsMetric { get; set; }

        public SettingsPageViewModel(SettingsService settingsService)
        {
            SettingsService = settingsService;
        }
    }
}
