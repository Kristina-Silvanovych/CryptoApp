using CommunityToolkit.Mvvm.Input;
using CryptoApp.Helpers.Interfaces;
using CryptoApp.Services.Interfaces;

namespace CryptoApp.ViewModels
{
    public class ConverterViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;
        private readonly INavigationService _navigationService;

        public IRelayCommand GoBackCommand { get; }
        public AsyncRelayCommand ConvertCommand { get; }

        public ConverterViewModel(ICryptoService cryptoService, INavigationService navigationService)
        {
            _cryptoService = cryptoService;
            _navigationService = navigationService;

            GoBackCommand = new RelayCommand(() => _navigationService.GoBack());
            ConvertCommand = new AsyncRelayCommand(ConvertAsync);
        }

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

        private async Task ConvertAsync()
        {
            if (string.IsNullOrEmpty(FromCoinId) || string.IsNullOrEmpty(ToCurrency))
                return;

            AmountTo = await _cryptoService.ConvertAsync(FromCoinId, ToCurrency, AmountFrom, "usd");
        }
    }
}
