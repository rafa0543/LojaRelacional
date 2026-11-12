using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using LojaRelacional.Data;
using Microsoft.Extensions.Logging;

namespace LojaRelacional;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddSingleton<LojaDatabase>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
