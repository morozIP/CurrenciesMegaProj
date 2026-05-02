using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Memory;
using CurrenciesMegaProj.Domain;
using CurrenciesMegaProj.Application;
using CurrenciesMegaProj.Infrastructure;
using CurrenciesMegaProj.MauiApp.ViewModels;

namespace MyMauiApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddMemoryCache();
		builder.Services.AddHttpClient<FrankfurterCurrencyService>();
		builder.Services.AddSingleton<ICurrencyService>(sp => 
			new CachedCurrencyService(
				sp.GetRequiredService<FrankfurterCurrencyService>(), 
				sp.GetRequiredService<IMemoryCache>()));

		builder.Services.AddTransient<ICurrencyConverter, CurrencyConverter>();
		
		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
