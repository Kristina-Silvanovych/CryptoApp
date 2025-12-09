using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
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
            _client.DefaultRequestHeaders.Add("User-Agent", "CryptoWatcherApp/1.0");
        }

        public async Task<string> GetStringAsync(string url)
        {
            var resp = await _client.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadAsStringAsync();
        }

        public void Dispose()
        {
            _client?.Dispose();
        }
    }
}
