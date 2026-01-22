using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MobileAppWeather.Services;
using MobileAppWeather.ViewModel;
using MobileAppWeather.Models;
using System.Collections.ObjectModel;

namespace MobileAppWeather.View
{
    public partial class ForecastPage : ContentPage
    {

        public ObservableCollection<ForecastItem> WeeklyForecast { get; set; } = new ObservableCollection<ForecastItem>();

        public ForecastPage(ForecastPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }

    }
}