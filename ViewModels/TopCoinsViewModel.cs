using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CryptoApp.Helpers.Interfaces;
using CryptoApp.Models;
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

            //LoadCoinsCommand = new AsyncRelayCommand(LoadCoinsAsync);
            OpenCoinCommand = new RelayCommand<string>(OpenCoin);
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

        public ICommand OpenCoinCommand { get; }

        private void OpenCoin(string coinId)
        {
            _navigationService.Navigate(typeof(CoinDetailsPage), coinId);
        }

    }
}

