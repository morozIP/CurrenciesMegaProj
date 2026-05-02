namespace CurrenciesMegaProj.Domain;

public record Currency(string Code, string Name);

public record ExchangeRate(string BaseCurrency, string TargetCurrency, decimal Rate, DateTime Date);
