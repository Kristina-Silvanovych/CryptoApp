using System;
using System.Net.Http;
using System.Threading.Tasks;
using CryptoApp.Services.Interfaces;

namespace CryptoApp.Services
{
    public class HttpService : IHttpService, IDisposable
    {
        private readonly HttpClient _client;

        public HttpService()
        {
            _client = new HttpClient();
            _client.Timeout = TimeSpan.FromSeconds(15);

            _client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        }

        public async Task<string> GetStringAsync(string url)
        {
            for (int i = 0; i < 3; i++) 
            {
                var resp = await _client.GetAsync(url);

                if ((int)resp.StatusCode == 429)
                {
                    await Task.Delay(1000); 
                    continue;
                }

                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadAsStringAsync();
            }

            throw new HttpRequestException("CoinGecko API rejected too many times (429). Try again later.");
        }

        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}
