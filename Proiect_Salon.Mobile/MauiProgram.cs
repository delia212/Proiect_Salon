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

        builder.Services.AddSingleton(new HttpClient());
        builder.Services.AddSingleton<ApiClient>();

        builder.Services.AddTransient<ProgramarePage>();

        return builder.Build();
    }
}
