using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurrenciesMegaProj.Domain;

namespace CurrenciesMegaProj.MauiApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ICurrencyService _currencyService;
    private readonly ICurrencyConverter _currencyConverter;

    [ObservableProperty]
    private ObservableCollection<Currency> _availableCurrencies = new();

    [ObservableProperty]
    private ObservableCollection<CurrencyItemViewModel> _selectedCurrencyItems = new();

    [ObservableProperty]
    private Currency? _selectedCurrencyToAdd;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    public bool IsNotBusy => !IsBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private CurrencyItemViewModel? _draggedItem;

    public MainViewModel(ICurrencyService currencyService, ICurrencyConverter currencyConverter)
    {
        _currencyService = currencyService;
        _currencyConverter = currencyConverter;
    }

    [RelayCommand]
    public async Task LoadCurrenciesAsync()
    {
        IsBusy = true;
        try
        {
            var currencies = await _currencyService.GetAvailableCurrenciesAsync();
            AvailableCurrencies.Clear();
            foreach (var currency in currencies.OrderBy(c => c.Code))
            {
                AvailableCurrencies.Add(currency);
            }

            // Add some defaults if empty
            if (SelectedCurrencyItems.Count == 0)
            {
                var eur = AvailableCurrencies.FirstOrDefault(c => c.Code == "EUR");
                if (eur != null)
                {
                    await AddSpecificCurrencyAsync(eur);
                }
                
                var usd = AvailableCurrencies.FirstOrDefault(c => c.Code == "USD");
                if (usd != null)
                {
                    await AddSpecificCurrencyAsync(usd);
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error loading currencies: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task AddCurrencyAsync()
    {
        if (SelectedCurrencyToAdd == null) return;
        await AddSpecificCurrencyAsync(SelectedCurrencyToAdd);
    }

    private async Task AddSpecificCurrencyAsync(Currency currency)
    {
        if (SelectedCurrencyItems.Any(x => x.Currency.Code == currency.Code)) return;

        IsBusy = true;
        try
        {
            decimal initialValue = 1;
            if (SelectedCurrencyItems.Count > 0)
            {
                var baseItem = SelectedCurrencyItems[0];
                initialValue = await _currencyConverter.ConvertAsync(baseItem.Currency.Code, currency.Code, baseItem.Value);
            }

            var newItem = new CurrencyItemViewModel(currency, initialValue, OnCurrencyValueChangedAsync);
            SelectedCurrencyItems.Add(newItem);
            await UpdateAllRelativeRatesAsync();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error adding currency: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OnCurrencyValueChangedAsync(CurrencyItemViewModel changedItem, decimal newValue)
    {
        // Don't set IsBusy here to avoid blocking UI during typing if possible, 
        // or handle carefully. For now, let's just do it.
        
        try
        {
            var allCodes = SelectedCurrencyItems.Select(x => x.Currency.Code).ToList();
            var results = await _currencyConverter.RecalculateAllAsync(changedItem.Currency.Code, newValue, allCodes);

            foreach (var result in results)
            {
                if (result.CurrencyCode == changedItem.Currency.Code) continue;

                var item = SelectedCurrencyItems.FirstOrDefault(x => x.Currency.Code == result.CurrencyCode);
                item?.UpdateValue(result.Value);
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error recalculating: {ex.Message}";
        }
    }
    
    [RelayCommand]
    public async Task RemoveCurrencyAsync(CurrencyItemViewModel item)
    {
        SelectedCurrencyItems.Remove(item);
        await UpdateAllRelativeRatesAsync();
    }

    [RelayCommand]
    private void DragStarting(CurrencyItemViewModel item)
    {
        DraggedItem = item;
    }

    [RelayCommand]
    private void Drop(CurrencyItemViewModel targetItem)
    {
        if (DraggedItem == null || targetItem == null || DraggedItem == targetItem)
        {
            DraggedItem = null;
            return;
        }

        int oldIndex = SelectedCurrencyItems.IndexOf(DraggedItem);
        int newIndex = SelectedCurrencyItems.IndexOf(targetItem);

        if (oldIndex != -1 && newIndex != -1)
        {
            SelectedCurrencyItems.Move(oldIndex, newIndex);
        }
        DraggedItem = null;
    }

    private async Task UpdateAllRelativeRatesAsync()
    {
        var allCodes = SelectedCurrencyItems.Select(x => x.Currency.Code).ToList();
        foreach (var item in SelectedCurrencyItems)
        {
            try
            {
                var rates = await _currencyConverter.GetRatesAsync(item.Currency.Code, allCodes);
                item.RelativeRates.Clear();
                foreach (var rate in rates)
                {
                    item.RelativeRates.Add(rate);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error updating rates for {item.Currency.Code}: {ex.Message}";
            }
        }
    }
}
