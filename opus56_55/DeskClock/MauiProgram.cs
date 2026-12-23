using DeskClock.Services;
using Microsoft.Extensions.Logging;

namespace DeskClock;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder.UseMauiApp<App>();

		builder.Services.AddMauiBlazorWebView();

		// 서비스는 인터페이스로 등록한다. 모두 앱 전체에서 하나만 사용하므로 Singleton.
		builder.Services.AddSingleton<IClockService, ClockService>();
		builder.Services.AddSingleton<ILunarService, LunarService>();
		builder.Services.AddSingleton<IHolidayService, HolidayService>();
		builder.Services.AddSingleton<IEventRepository, EventRepository>();
		builder.Services.AddSingleton<ISettingsService, SettingsService>();
		builder.Services.AddSingleton<IDisplayService, DisplayService>();
		builder.Services.AddSingleton<IAppLifecycleService, AppLifecycleService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}