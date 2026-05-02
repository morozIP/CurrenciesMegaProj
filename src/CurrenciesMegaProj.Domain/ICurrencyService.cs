namespace CurrenciesMegaProj.Domain;

public interface ICurrencyService
{
    Task<IEnumerable<Currency>> GetAvailableCurrenciesAsync();
    Task<ExchangeRate> GetExchangeRateAsync(string fromCurrency, string toCurrency);
}
