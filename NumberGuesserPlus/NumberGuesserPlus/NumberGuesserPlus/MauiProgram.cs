using Microsoft.Extensions.Logging;
using NumberGuesserPlus.Core.Business;
using NumberGuesserPlus.Core.Entities;
using NumberGuesserPlus.Core.Services;
using NumberGuesserPlus.Infrastructure.Repo;
using NumberGuesserPlus.ViewModels;
using NumberGuesserPlus.Views;

namespace NumberGuesserPlus
{
    public static class MauiProgram
    {
        public static  MauiAppBuilder? builder;
        public static MauiAppBuilder? Builder => builder;
        public static MauiApp CreateMauiApp()
        {
            
            builder = MauiApp.CreateBuilder();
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
            var repoConfig = new RepoConfig { Path = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) };    

            builder.Services.AddSingleton(repoConfig);
            builder.Services.AddSingleton<IGameRepository, GameRepository>();
            builder.Services.AddSingleton<GameUseCases>();

            // Register ViewModels and Pages
            builder.Services.AddTransient<GameViewModel>();
            builder.Services.AddTransient<GameView>();
            
            return builder.Build();
        }
    }
}
