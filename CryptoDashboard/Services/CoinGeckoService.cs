using System.Net.Http.Json;
using CryptoDashboard.Models;

namespace CryptoDashboard.Services;

public class CoinGeckoService
{
    private readonly HttpClient _httpClient;

    public CoinGeckoService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CryptoCoin>> GetTopCoinsByMarketCapAsync(int count = 20, string currency = "usd")
    {
        var url = $"coins/markets?vs_currency={currency}&order=market_cap_desc&per_page={count}&page=1&sparkline=false";
        var result = await _httpClient.GetFromJsonAsync<List<CryptoCoin>>(url);
        return result ?? new List<CryptoCoin>();
    }
}
