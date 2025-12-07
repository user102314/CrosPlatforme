// Fichier : NotesApp/ViewModels/MainViewModel.cs

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Services.Business; // Pour le service de synchronisation
using System.Threading.Tasks;

namespace NotesApp.ViewModels
{
    // La classe doit hériter de ObservableObject pour le MVVM Toolkit
    public partial class MainViewModel : ObservableObject
    {
        private readonly ISyncService _syncService;
        // Vous pouvez aussi injecter le NoteManager si nécessaire
        // private readonly NoteManager _noteManager; 

        // 1. 🎯 Constructeur pour l'Injection de Dépendances
        // Le conteneur IoC injectera l'implémentation de ISyncService
        public MainViewModel(ISyncService syncService) //, NoteManager noteManager)
        {
            _syncService = syncService;
            // _noteManager = noteManager;
        }

        // --- Commandes de Navigation (Corrigées) ---

        [RelayCommand]
        private async Task AjouterNote()
        {
            // 🛑 CORRECTION : Utilisation de la syntaxe relative simple pour les routes enregistrées
            // La route "AjouterNotePage" doit avoir été enregistrée dans AppShell.cs
            await Shell.Current.GoToAsync("AjouterNotePage");
        }

        [RelayCommand]
        private async Task VoirNotes()
        {
            // 🛑 CORRECTION : Utilisation de la syntaxe relative simple pour les routes enregistrées
            // La route "VoirNotesPage" doit avoir été enregistrée dans AppShell.cs
            await Shell.Current.GoToAsync("VoirNotesPage");
        }

        // --- Exemple de commande de synchronisation (Optionnel) ---

        [RelayCommand]
        private async Task Synchroniser()
        {
            // Exemple d'utilisation du service Web injecté
            var remoteNotes = await _syncService.GetRemoteNotesAsync();

            if (remoteNotes != null && remoteNotes.Count > 0)
            {
                // Logique pour mettre à jour la base de données locale
                // Exemple: Application.Current.MainPage.DisplayAlert("Sync", $"Chargement de {remoteNotes.Count} notes distantes.", "OK");
            }
            else
            {
                // Exemple: Application.Current.MainPage.DisplayAlert("Sync", "Aucune note trouvée sur le serveur.", "OK");
            }
        }
    }
}