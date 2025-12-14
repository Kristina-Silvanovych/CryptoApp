using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryptoApp.Helpers.Interfaces;
using CryptoApp.Models;
using CryptoApp.Services;
using CryptoApp.Services.Interfaces;
using CryptoApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CryptoApp.ViewModels
{
    public class TopCoinsViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;
        private readonly INavigationService _navigationService;

        public ICommand OpenCoinCommand { get; }
        public ICommand OpenSearchCommand { get; }
        public ICommand OpenConverterCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        public ObservableCollection<Coin> Coins { get; set; } = new ObservableCollection<Coin>();

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => Set(ref _isLoading, value);
        }

        public AsyncRelayCommand LoadCoinsCommand { get; }

        public TopCoinsViewModel(ICryptoService cryptoService, INavigationService navigationService)
        {
            _cryptoService = cryptoService;
            _navigationService = navigationService;

            LoadCoinsCommand = new AsyncRelayCommand(LoadCoinsAsync);
            OpenCoinCommand = new RelayCommand<string>(OpenCoin);

            OpenSearchCommand = new RelayCommand(OpenSearch);
            OpenConverterCommand = new RelayCommand(OpenConverter);
            OpenSettingsCommand = new RelayCommand(OpenSettings);

            LoadCoinsCommand.Execute(null);
        }

        private async Task LoadCoinsAsync()
        {
            IsLoading = true;
            var topCoins = await _cryptoService.GetTopCoinsAsync(10);
            Coins.Clear();
            foreach (var coin in topCoins)
                Coins.Add(coin);
            IsLoading = false;
        }


        private void OpenCoin(string coinId)
        {
            _navigationService.Navigate(
                new CoinDetailsPage(coinId, _cryptoService, _navigationService)
            );
        }

        private void OpenSearch()
        {
            _navigationService.Navigate(new SearchPage(_cryptoService, _navigationService));
        }

        private void OpenConverter()
        {
            _navigationService.Navigate(new ConverterPage(_cryptoService, _navigationService));
        }

        private void OpenSettings()
        {
            _navigationService.Navigate(new SettingsPage(_cryptoService, _navigationService));
        }
    }
}

