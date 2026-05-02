using CurrenciesMegaProj.Domain;
using Microsoft.Extensions.Caching.Memory;

namespace CurrenciesMegaProj.Infrastructure;

public class CachedCurrencyService : ICurrencyService
{
    private readonly ICurrencyService _innerService;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);

    public CachedCurrencyService(ICurrencyService innerService, IMemoryCache cache)
    {
        _innerService = innerService;
        _cache = cache;
    }

    public async Task<IEnumerable<Currency>> GetAvailableCurrenciesAsync()
    {
        const string cacheKey = "available_currencies";
        if (!_cache.TryGetValue(cacheKey, out IEnumerable<Currency>? currencies))
        {
            currencies = await _innerService.GetAvailableCurrenciesAsync();
            _cache.Set(cacheKey, currencies, CacheDuration);
        }
        return currencies ?? Enumerable.Empty<Currency>();
    }

    public async Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency)
    {
        string cacheKey = $"rate_{fromCurrency}_{toCurrency}";
        if (!_cache.TryGetValue(cacheKey, out ExchangeRate? rate))
        {
            rate = await _innerService.GetExchangeRateAsync(fromCurrency, toCurrency);
            _cache.Set(cacheKey, rate, CacheDuration);
        }
        return rate!;
    }
}
