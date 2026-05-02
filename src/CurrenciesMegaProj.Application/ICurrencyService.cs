using CurrenciesMegaProj.Domain;

namespace CurrenciesMegaProj.Application;

public interface ICurrencyService
{
    Task<IEnumerable<Currency>> GetAvailableCurrenciesAsync();
    Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency);
    Task<decimal> ConvertAsync(string fromCurrency, string toCurrency, decimal amount);
}
