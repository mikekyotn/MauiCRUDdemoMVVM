using MauiCRUDdemoMVVM.Services;
using MauiCRUDdemoMVVM.ViewModel;
using Microsoft.Extensions.Logging;

namespace MauiCRUDdemoMVVM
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
            //Add all the services here
            builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);
            builder.Services.AddSingleton<IGeolocation>(Geolocation.Default);
            builder.Services.AddSingleton<IMap>(Map.Default);
            builder.Services.AddSingleton<MonkeyService>();
            builder.Services.AddSingleton<MonkeysViewModel>();
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<MonkeyDetailsViewModel>(); //transient because it will be different each time
            builder.Services.AddTransient<DetailsPage>();
            return builder.Build();
        }
    }
}
