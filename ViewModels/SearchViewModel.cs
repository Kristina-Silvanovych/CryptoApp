using CommunityToolkit.Mvvm.Input;
using CryptoApp.Helpers.Interfaces;
using CryptoApp.Models;
using CryptoApp.Services.Interfaces;
using System.Collections.ObjectModel;

namespace CryptoApp.ViewModels
{
    public class SearchViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;
        private readonly INavigationService _navigationService;

        public IRelayCommand GoBackCommand { get; }
        public AsyncRelayCommand SearchCommand { get; }

        public SearchViewModel(ICryptoService cryptoService, INavigationService navigationService)
        {
            _cryptoService = cryptoService;
            _navigationService = navigationService;

            GoBackCommand = new RelayCommand(() => _navigationService.GoBack());
            SearchCommand = new AsyncRelayCommand(SearchAsync);
        }

        private string _query;
        public string Query
        {
            get => _query;
            set
            {
                Set(ref _query, value);
                SearchCommand.Execute(null);
            }
        }

        public ObservableCollection<SearchCoin> SearchResults { get; set; } = new();

        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(Query))
            {
                SearchResults.Clear();
                return;
            }

            var result = await _cryptoService.SearchCoinsAsync(Query);

            SearchResults.Clear();
            foreach (var coin in result)
                SearchResults.Add(coin);
        }
    }
}
