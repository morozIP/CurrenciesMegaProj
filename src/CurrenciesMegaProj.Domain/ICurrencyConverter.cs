namespace CurrenciesMegaProj.Domain;

public interface ICurrencyConverter
{
    Task<decimal> ConvertAsync(string fromCurrency, string toCurrency, decimal amount);
    Task<IEnumerable<(string CurrencyCode, decimal Value)>> RecalculateAllAsync(
        string changedCurrencyCode, 
        decimal newValue, 
        IEnumerable<string> allCurrencyCodes);

    Task<IEnumerable<ExchangeRate>> GetRatesAsync(string baseCurrency, IEnumerable<string> targetCurrencies);
}
