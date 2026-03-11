using Microsoft.Extensions.Logging;
using SystemLosowania.View;
using SystemLosowania.Services;



namespace SystemLosowania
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
           

            builder.Services.AddSingleton<ClassStorageService>();
            builder.Services.AddSingleton<RandomPickerService>();

            
            builder.Services.AddSingleton<ClassesPage>();

            Routing.RegisterRoute(nameof(StudentsPage), typeof(StudentsPage));

            return builder.Build();
        }
    }
}
