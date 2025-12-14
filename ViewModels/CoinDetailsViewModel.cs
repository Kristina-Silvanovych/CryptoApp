using CryptoApp.Helpers;
using CryptoApp.Models;
using CryptoApp.Services.Interfaces;
using OxyPlot.Axes;
using OxyPlot.Series;
using OxyPlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CryptoApp.Helpers.Interfaces;

namespace CryptoApp.ViewModels
{
    public class CoinDetailsViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;
        private readonly INavigationService _navigationService;
        private readonly string _coinId;
        public RelayCommand GoBackCommand { get; }

        public CoinDetailsViewModel(ICryptoService cryptoService, INavigationService navigationService, string coinId)
        {
            _cryptoService = cryptoService;
            _navigationService = navigationService;
            _coinId = coinId;

            GoBackCommand = new RelayCommand(() => _navigationService.GoBack());

            LoadCoinCommand = new AsyncRelayCommand(LoadCoinAsync);
            LoadCoinCommand.Execute(null);
        }

        private CoinDetails _coin;
        public CoinDetails Coin
        {
            get => _coin;
            set => Set(ref _coin, value);
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => Set(ref _isLoading, value);
        }

        public AsyncRelayCommand LoadCoinCommand { get; }

        private PlotModel _priceChart;
        public PlotModel PriceChart
        {
            get => _priceChart;
            set => Set(ref _priceChart, value);
        }

        private async Task LoadCoinAsync()
        {
            if (string.IsNullOrEmpty(_coinId)) return;
            IsLoading = true;

            Coin = await _cryptoService.GetCoinDetailsAsync(_coinId);

            var history = await _cryptoService.GetCoinMarketChartAsync(_coinId, "usd", 30);

            var plotModel = new PlotModel { Title = "Price chart (USD)" };
            var series = new LineSeries
            {
                Color = OxyColors.SkyBlue,
                StrokeThickness = 2
            };

            foreach (var point in history)
            {
                series.Points.Add(new DataPoint(DateTimeAxis.ToDouble(point.Time), (double)point.Price));
            }

            plotModel.Series.Add(series);
            plotModel.Axes.Add(new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                StringFormat = "MMM dd",
                Title = "Date"
            });
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Price (USD)"
            });

            PriceChart = plotModel;
            IsLoading = false;
        }
    }
}

