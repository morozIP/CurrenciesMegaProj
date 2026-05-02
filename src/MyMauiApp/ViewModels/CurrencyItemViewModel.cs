using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CurrenciesMegaProj.Domain;

namespace CurrenciesMegaProj.MauiApp.ViewModels;

public partial class CurrencyItemViewModel : ObservableObject
{
    private readonly Func<CurrencyItemViewModel, decimal, Task> _onValueChangedAsync;
    private bool _isUpdating;

    [ObservableProperty]
    private Currency _currency;

    [ObservableProperty]
    private ObservableCollection<ExchangeRate> _relativeRates = new();

    private decimal _value;
    public decimal Value
    {
        get => _value;
        set
        {
            if (SetProperty(ref _value, value))
            {
                if (!_isUpdating)
                {
                    _onValueChangedAsync?.Invoke(this, value);
                }
            }
        }
    }

    public CurrencyItemViewModel(Currency currency, decimal value, Func<CurrencyItemViewModel, decimal, Task> onValueChangedAsync)
    {
        _currency = currency;
        _value = value;
        _onValueChangedAsync = onValueChangedAsync;
    }

    public void UpdateValue(decimal newValue)
    {
        _isUpdating = true;
        Value = newValue;
        _isUpdating = false;
    }
}
