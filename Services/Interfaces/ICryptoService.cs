using CryptoApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.Services.Interfaces
{
    public interface ICryptoService
    {
        Task<List<Coin>> GetTopCoinsAsync(int perPage = 10, string vsCurrency = "usd");
        Task<CoinDetails> GetCoinDetailsAsync(string id, string vsCurrency = "usd");
        Task<List<SearchCoin>> SearchCoinsAsync(string query);
        Task<decimal> ConvertAsync(string fromId, string toId, decimal amount, string vsCurrency = "usd");
        Task<List<OhlcPoint>> GetOhlcAsync(string id, int days = 7, string vsCurrency = "usd");

        Task<List<PricePoint>> GetCoinMarketChartAsync(string id, string vsCurrency = "usd", int days = 30);
    }
}
