// Fichier : NotesApp/ViewModels/AjouterNoteViewModel.cs

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Model.Business;
using NotesApp.Model.Entities;
using NotesApp.Services.Business;
using System.Threading.Tasks;

namespace NotesApp.ViewModels
{
    public partial class AjouterNoteViewModel : ObservableObject
    {
        // Services injectés
        private readonly NoteManager _noteManager;
        private readonly ISyncService _syncService;

        // Propriétés de binding pour les champs de saisie
        [ObservableProperty]
        private string titre;

        [ObservableProperty]
        private string contenu;

        // Constructeur qui reçoit les services par Injection de Dépendances (IoC)
        public AjouterNoteViewModel(NoteManager noteManager, ISyncService syncService)
        {
            _noteManager = noteManager;
            _syncService = syncService;
        }

        [RelayCommand]
        private async Task Enregistrer()
        {
            if (string.IsNullOrWhiteSpace(Titre))
            {
                await Shell.Current.DisplayAlert("Erreur", "Le titre est obligatoire", "OK");
                return;
            }

            // 1. Création de l'objet Note (utilise les propriétés Titre/Contenu de l'entité locale)
            var note = new Note
            {
                Titre = Titre,
                Contenu = Contenu ?? string.Empty,
                DateCreation = DateTime.Now
            };

            // 2. Enregistrement Local
            var success = await _noteManager.AddNoteAsync(note);

            if (success)
            {
                // 3. Synchronisation Web
                // L'objet Note est envoyé au service Web pour être sérialisé (Titre/Contenu -> Title/Body)
                var remoteNote = await _syncService.CreateRemoteNoteAsync(note);

                if (remoteNote != null)
                {
                    // La note est synchronisée.
                    await Shell.Current.DisplayAlert("Succès", "Note ajoutée et synchronisée avec succès", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Avertissement", "Note ajoutée localement, mais la synchronisation Web a échoué. Vérifiez votre connexion.", "OK");
                }

                // 4. Nettoyage et navigation
                Titre = string.Empty;
                Contenu = string.Empty;
                await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                await Shell.Current.DisplayAlert("Erreur", "Impossible d'ajouter la note localement.", "OK");
            }
        }

        [RelayCommand]
        private async Task Annuler()
        {
            Titre = string.Empty;
            Contenu = string.Empty;
            // Retour à la page principale de l'application
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}