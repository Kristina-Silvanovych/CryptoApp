using CryptoApp.Helpers;
using CryptoApp.Models;
using CryptoApp.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.ViewModels
{
    public class SearchViewModel : BaseViewModel
    {
        private readonly ICryptoService _cryptoService;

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

        public ObservableCollection<SearchCoin> SearchResults { get; set; } = new ObservableCollection<SearchCoin>();

        public AsyncRelayCommand SearchCommand { get; }

        public SearchViewModel(ICryptoService cryptoService)
        {
            _cryptoService = cryptoService;
            SearchCommand = new AsyncRelayCommand(SearchAsync);
        }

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
