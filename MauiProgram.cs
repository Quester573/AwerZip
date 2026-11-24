using AwerZip.Pages;
using AwerZip.Services.ChoosenFilesHandler;
using AwerZip.Services.FileMapManager;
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
            builder.Services.AddSingleton<ChoosenFilesList>();
            builder.Services.AddSingleton<FilesManager>();
            builder.Services.AddSingleton<ArchesManager>();

            builder.Services.AddTransient<FilesViewer>();
            builder.Services.AddTransient<FilesViewerVM>();
            builder.Services.AddTransient<ImagesViewer>();
            builder.Services.AddTransient<ImagesViewerVM>();

            return builder.Build();
        }
    }
}
