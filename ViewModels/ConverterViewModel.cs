using CryptoApp.Helpers;
using CryptoApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.ViewModels
{
    public class ConverterViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;

        private string _fromCoinId;
        public string FromCoinId
        {
            get => _fromCoinId;
            set => Set(ref _fromCoinId, value);
        }

        private string _toCurrency;
        public string ToCurrency
        {
            get => _toCurrency;
            set => Set(ref _toCurrency, value);
        }

        private decimal _amountFrom;
        public decimal AmountFrom
        {
            get => _amountFrom;
            set => Set(ref _amountFrom, value);
        }

        private decimal _amountTo;
        public decimal AmountTo
        {
            get => _amountTo;
            set => Set(ref _amountTo, value);
        }

        public AsyncRelayCommand ConvertCommand { get; }

        public ConverterViewModel(ICryptoService cryptoService)
        {
            _cryptoService = cryptoService;
            ConvertCommand = new AsyncRelayCommand(ConvertAsync);
        }

        private async Task ConvertAsync()
        {
            if (string.IsNullOrEmpty(FromCoinId) || string.IsNullOrEmpty(ToCurrency)) return;

            AmountTo = await _cryptoService.ConvertAsync(FromCoinId, ToCurrency, AmountFrom, "usd");
        }
    }
}
