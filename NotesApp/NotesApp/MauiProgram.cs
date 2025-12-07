using Microsoft.Extensions.Logging;
using NotesApp.Infrastructure.Persistance;
using NotesApp.Model.Business;
using NotesApp.Services.Business;
using NotesApp.ViewModels;
using NotesApp.Views;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.Controls.Hosting;
using NotesApp.Infrastructure.WebServices; 

namespace NotesApp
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


            builder.Services.AddSingleton<ContextDAO>();
            builder.Services.AddSingleton<IDAONote, DAONoteImpl>();
            builder.Services.AddSingleton<NoteManager>();

            builder.Services.AddSingleton<ISyncService, JsonPlaceholderSyncService>();

            builder.Services.AddTransient<MainViewModel>();
            builder.Services.AddTransient<AjouterNoteViewModel>();
            builder.Services.AddTransient<VoirNotesViewModel>();

            // Enregistrement des Views
            // 🆕 AJOUT CRUCIAL : L'AppShell doit être enregistré pour pouvoir être injecté dans App.xaml.cs
            builder.Services.AddTransient<AppShell>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AjouterNotePage>();
            builder.Services.AddTransient<VoirNotesPage>();

            return builder.Build();
        }
    }
}