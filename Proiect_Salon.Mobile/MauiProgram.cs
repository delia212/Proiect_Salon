using Microsoft.Extensions.Logging;
using Proiect_Salon.Mobile.Pages;
using Proiect_Salon.Mobile.Services;

namespace Proiect_Salon.Mobile;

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

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // HttpClient configurat corect (BaseAddress + Timeout)
        builder.Services.AddSingleton(sp =>
        {
            var http = new HttpClient
            {
                BaseAddress = new Uri(ApiConfig.BaseUrl),
                Timeout = TimeSpan.FromSeconds(20)
            };

            return http;
        });

        builder.Services.AddSingleton<ApiClient>();

        // Pagini (DI)
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<ServiciiPage>();
        builder.Services.AddTransient<ProgramarePage>();
        builder.Services.AddTransient<ProgramariMePage>();
        builder.Services.AddTransient<WelcomePage>();

        return builder.Build();
    }
}
