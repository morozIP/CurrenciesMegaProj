using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurrenciesMegaProj.Application;
using CurrenciesMegaProj.Domain;

namespace CurrenciesMegaProj.MauiApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ICurrencyService _currencyService;

    [ObservableProperty]
    private ObservableCollection<Currency> _currencies = new();

    [ObservableProperty]
    private Currency? _selectedFromCurrency;

    [ObservableProperty]
    private Currency? _selectedToCurrency;

    [ObservableProperty]
    private decimal _amount = 1;

    [ObservableProperty]
    private string _result = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    public bool IsNotBusy => !IsBusy;

    public MainViewModel(ICurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    [RelayCommand]
    public async Task LoadCurrenciesAsync()
    {
        IsBusy = true;
        try
        {
            var currencies = await _currencyService.GetAvailableCurrenciesAsync();
            Currencies.Clear();
            foreach (var currency in currencies.OrderBy(c => c.Code))
            {
                Currencies.Add(currency);
            }

            SelectedFromCurrency = Currencies.FirstOrDefault(c => c.Code == "EUR");
            SelectedToCurrency = Currencies.FirstOrDefault(c => c.Code == "USD");
        }
        catch (Exception ex)
        {
            Result = $"Error loading currencies: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task ConvertAsync()
    {
        if (SelectedFromCurrency == null || SelectedToCurrency == null)
        {
            Result = "Please select currencies";
            return;
        }

        IsBusy = true;
        try
        {
            var convertedAmount = await _currencyService.ConvertAsync(
                SelectedFromCurrency.Code, 
                SelectedToCurrency.Code, 
                Amount);
            
            Result = $"{Amount} {SelectedFromCurrency.Code} = {convertedAmount:N2} {SelectedToCurrency.Code}";
        }
        catch (Exception ex)
        {
            Result = $"Error: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
