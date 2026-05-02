using System.Net.Http.Json;
using CurrenciesMegaProj.Application;
using CurrenciesMegaProj.Domain;
using CurrenciesMegaProj.Infrastructure.DTOs;

namespace CurrenciesMegaProj.Infrastructure;

public class FrankfurterCurrencyService : ICurrencyService
{
    private readonly HttpClient _httpClient;

    public FrankfurterCurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.frankfurter.app/");
    }

    public async Task<IEnumerable<Currency>> GetAvailableCurrenciesAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<Dictionary<string, string>>("currencies");
        if (response == null) return Enumerable.Empty<Currency>();

        return response.Select(x => new Currency(x.Key, x.Value));
    }

    public async Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency)
    {
        if (fromCurrency == toCurrency)
            return new ExchangeRate(fromCurrency, toCurrency, 1m, DateTime.Now);

        var response = await _httpClient.GetFromJsonAsync<FrankfurterLatestResponse>($"latest?from={fromCurrency}&to={toCurrency}");
        if (response == null || !response.Rates.ContainsKey(toCurrency))
            throw new Exception("Failed to get exchange rate");

        return new ExchangeRate(fromCurrency, toCurrency, response.Rates[toCurrency], DateTime.Parse(response.Date));
    }

    public async Task<decimal> ConvertAsync(string fromCurrency, string toCurrency, decimal amount)
    {
        if (fromCurrency == toCurrency) return amount;

        var rate = await GetExchangeRateAsync(fromCurrency, toCurrency);
        return amount * rate.Rate;
    }
}
