using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PersonalJournalAppApp.Data;
using PersonalJournalAppApp.Services;

namespace PersonalJournalAppApp;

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
			});

		builder.Services.AddMauiBlazorWebView();
		builder.Services.AddScoped<JournalService>();
		builder.Services.AddScoped<AuthService>();
		// builder.Services.AddDbContext<AppDbContext>();


#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
