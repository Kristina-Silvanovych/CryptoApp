using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CryptoApp.Models
{
    public class MarketData
    {
        [JsonProperty("current_price")]
        public Dictionary<string, decimal> CurrentPrice { get; set; }

        [JsonProperty("market_cap")]
        public Dictionary<string, decimal> MarketCap { get; set; }

        [JsonProperty("total_volume")]
        public Dictionary<string, decimal> TotalVolume { get; set; }

        [JsonProperty("price_change_percentage_24h")]
        public decimal? PriceChange24h { get; set; }

        [JsonProperty("price_change_percentage_7d")]
        public decimal? PriceChange7d { get; set; }
    }
}
