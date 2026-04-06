using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SymmetryVolumeApp.Services;
using SymmetryVolumeApp.ViewModels;
using SymmetryVolumeApp.Views;

namespace SymmetryVolumeApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("SpaceGrotesk-Bold.ttf", "SpaceBold");
                fonts.AddFont("SpaceGrotesk-Regular.ttf", "SpaceRegular");
                fonts.AddFont("Orbitron-Bold.ttf", "OrbitronBold");
                fonts.AddFont("JetBrainsMono-Regular.ttf", "Mono");
            });

        // Services
        builder.Services.AddSingleton<ISymmetryDetectionService, SymmetryDetectionService>();
        builder.Services.AddSingleton<IVolumeCalculatorService, VolumeCalculatorService>();
        builder.Services.AddSingleton<ICameraService, CameraService>();

        // ViewModels
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<ResultViewModel>();

        // Views
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ResultPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
