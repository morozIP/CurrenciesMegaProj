using CurrenciesMegaProj.Domain;

namespace CurrenciesMegaProj.Application;

public class CurrencyConverter : ICurrencyConverter
{
    private readonly ICurrencyService _currencyService;

    public CurrencyConverter(ICurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    public async Task<decimal> ConvertAsync(string fromCurrency, string toCurrency, decimal amount)
    {
        if (fromCurrency == toCurrency) return amount;
        
        var rate = await _currencyService.GetExchangeRateAsync(fromCurrency, toCurrency);
        return amount * rate.Rate;
    }

    public async Task<IEnumerable<(string CurrencyCode, decimal Value)>> RecalculateAllAsync(
        string changedCurrencyCode, 
        decimal newValue, 
        IEnumerable<string> allCurrencyCodes)
    {
        var results = new List<(string CurrencyCode, decimal Value)>();
        
        foreach (var code in allCurrencyCodes)
        {
            if (code == changedCurrencyCode)
            {
                results.Add((code, newValue));
                continue;
            }

            var convertedValue = await ConvertAsync(changedCurrencyCode, code, newValue);
            results.Add((code, convertedValue));
        }

        return results;
    }

    public async Task<IEnumerable<ExchangeRate>> GetRatesAsync(string baseCurrency, IEnumerable<string> targetCurrencies)
    {
        var results = new List<ExchangeRate>();
        foreach (var target in targetCurrencies)
        {
            if (baseCurrency == target) continue;
            var rate = await _currencyService.GetExchangeRateAsync(baseCurrency, target);
            results.Add(rate);
        }
        return results;
    }
}
