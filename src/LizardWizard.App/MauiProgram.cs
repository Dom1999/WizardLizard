using LizardWizard.App.ViewModels;
using LizardWizard.App.Views;
using LizardWizard.App.Services;
using Microsoft.Extensions.Logging;

namespace LizardWizard.App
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
            
            builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
            builder.Services.AddSingleton<HeaderViewModel>();
            builder.Services.AddSingleton<ReptileListViewModel>();

            builder.Services.AddTransient<EntryViewModel>();
            builder.Services.AddTransient<EntryPage>();

            builder.Services.AddTransient<CalendarViewModel>();
            builder.Services.AddTransient<CalendarPage>();

            return builder.Build();
        }
    }
}
