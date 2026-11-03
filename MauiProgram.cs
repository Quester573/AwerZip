using AwerZip.Pages;
using AwerZip.Services.FilesScanner;
using AwerZip.VMs;
using Microsoft.Extensions.Logging;

namespace AwerZip
{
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
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainPageVM>();
            builder.Services.AddTransient<FilesViewer>();
            builder.Services.AddTransient<FilesViewerVM>();
            builder.Services.AddTransient<ImagesViewer>();
            builder.Services.AddTransient<ImagesViewerVM>();

            return builder.Build();
        }
    }
}
