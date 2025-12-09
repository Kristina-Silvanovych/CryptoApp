using CryptoApp.Models;
using CryptoApp.Services.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.Services
{
    public class CoinGeckoService : ICryptoService
    {
        private readonly IHttpService _http;
        private const string BaseUrl = "https://api.coingecko.com/api/v3";
        public CoinGeckoService(IHttpService http)
        {
            _http = http;
        }

        public async Task<List<Coin>> GetTopCoinsAsync(int perPage = 10, string vsCurrency = "usd")
        {
            string url = $"{BaseUrl}/coins/markets?vs_currency={vsCurrency}&order=market_cap_desc&per_page={perPage}&page=1&sparkline=false";
            var json = await _http.GetStringAsync(url);
            var coins = JsonConvert.DeserializeObject<List<Coin>>(json);
            return coins ?? new List<Coin>();
        }

        public async Task<CoinDetails> GetCoinDetailsAsync(string id, string vsCurrency = "usd")
        {
            string url = $"{BaseUrl}/coins/{id}?localization=false&tickers=true&market_data=true";
            var json = await _http.GetStringAsync(url);
            var coinDetails = JsonConvert.DeserializeObject<CoinDetails>(json);
            return coinDetails;
        }

        public async Task<List<SearchCoin>> SearchCoinsAsync(string query)
        {
            string url = $"{BaseUrl}/search?query={Uri.EscapeDataString(query)}";
            var json = await _http.GetStringAsync(url);
            var j = JObject.Parse(json);

            var coins = j["coins"]?.Select(c => new SearchCoin
            {
                Id = c["id"]?.ToString(),
                Name = c["name"]?.ToString(),
                Symbol = c["symbol"]?.ToString()
            }).ToList();

            return coins ?? new List<SearchCoin>();
        }

        public async Task<decimal> ConvertAsync(string fromId, string toId, decimal amount, string vsCurrency = "usd")
        {
            var from = await GetCoinDetailsAsync(fromId, vsCurrency);
            var to = await GetCoinDetailsAsync(toId, vsCurrency);

            var fromPrice = from.MarketData.CurrentPrice.ContainsKey(vsCurrency)
                ? from.MarketData.CurrentPrice[vsCurrency]
                : 0;

            var toPrice = to.MarketData.CurrentPrice.ContainsKey(vsCurrency)
                ? to.MarketData.CurrentPrice[vsCurrency]
                : 0;

            if (toPrice == 0) return 0;

            decimal valueInVs = amount * fromPrice;
            decimal targetAmount = valueInVs / toPrice;
            return targetAmount;
        }

        public async Task<List<OhlcPoint>> GetOhlcAsync(string id, int days = 7, string vsCurrency = "usd")
        {
            string url = $"{BaseUrl}/coins/{id}/ohlc?vs_currency={vsCurrency}&days={days}";
            var json = await _http.GetStringAsync(url);
            var arr = JsonConvert.DeserializeObject<List<List<decimal>>>(json);

            return arr?.Select(item => new OhlcPoint
            {
                Timestamp = (long)item[0],
                Open = item[1],
                High = item[2],
                Low = item[3],
                Close = item[4]
            }).ToList() ?? new List<OhlcPoint>();
        }

        public async Task<List<PricePoint>> GetCoinMarketChartAsync(string id, string vsCurrency = "usd", int days = 30)
        {
            string url = $"{BaseUrl}/coins/{id}/market_chart?vs_currency={vsCurrency}&days={days}";
            var json = await _http.GetStringAsync(url);
            var j = JsonConvert.DeserializeObject<dynamic>(json);

            var prices = new List<PricePoint>();

            foreach (var p in j.prices)
            {
                prices.Add(new PricePoint
                {
                    Time = DateTimeOffset.FromUnixTimeMilliseconds((long)p[0]).DateTime,
                    Price = (decimal)p[1]
                });
            }

            return prices;
        }
    }
}