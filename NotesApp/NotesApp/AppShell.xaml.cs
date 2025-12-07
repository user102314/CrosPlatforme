// Fichier : AppShell.xaml.cs

using Microsoft.Extensions.DependencyInjection; // N'est plus nécessaire ici
using NotesApp.Views;

namespace NotesApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("AjouterNotePage", typeof(AjouterNotePage));
            Routing.RegisterRoute("VoirNotesPage", typeof(VoirNotesPage));

            // 🛑 SUPPRIMER CE CODE. Il est désormais géré par le constructeur de délégation de MainPage.
            /*
            homeShell.ContentTemplate = new DataTemplate(() =>
                Application.Current.Handler.MauiContext.Services.GetRequiredService<MainPage>());
            */

            // Si vous avez d'autres initialisations ici, laissez-les.
        }
    }
}