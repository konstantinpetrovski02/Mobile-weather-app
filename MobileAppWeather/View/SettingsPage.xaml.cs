using MobileAppWeather.Services;
using MobileAppWeather.ViewModel;

namespace MobileAppWeather.View
{
    public partial class SettingsPage : ContentPage
    {
        private readonly SettingsService _settingsService;

        public SettingsPage(SettingsPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _settingsService = viewModel.SettingsService ?? throw new InvalidOperationException("SettingsService is not initialized.");
            UpdateTheme();
        }


        private void UpdateTheme()
        {
            Application.Current.UserAppTheme = IsDarkTheme ? AppTheme.Dark : AppTheme.Light;
        }

        public bool IsDarkTheme
        {
            get => _settingsService.GetTheme() == "Dark";
            set
            {
                var currentTheme = _settingsService.GetTheme();
                if (currentTheme != (value ? "Dark" : "Light"))
                {
                    _settingsService.SetTheme(value ? "Dark" : "Light");
                    UpdateTheme();
                }
            }
        }

        public bool IsMetric
        {
            get => _settingsService.GetUnitSystem() == "Metric";
            set
            {
                if (_settingsService.GetUnitSystem() != (value ? "Metric" : "Imperial"))
                {
                    _settingsService.SetUnitSystem(value ? "Metric" : "Imperial");
                }
            }
        }

        private void OnThemeToggled(object sender, ToggledEventArgs e)
        {
            IsDarkTheme = e.Value;
        }

        private void OnUnitsToggled(object sender, ToggledEventArgs e)
        {
            IsMetric = e.Value;
        }
    }
}