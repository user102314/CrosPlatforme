// Fichier : NotesApp/ViewModels/VoirNotesViewModel.cs

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Model.Business;
using NotesApp.Model.Entities;
using NotesApp.Services.Business; // 🛑 NOUVELLE DÉPENDANCE INJECTÉE
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq; // 🛑 AJOUT NÉCESSAIRE pour la méthode .Where et .All

namespace NotesApp.ViewModels
{
    public partial class VoirNotesViewModel : ObservableObject
    {
        private readonly NoteManager _noteManager;
        private readonly ISyncService _syncService; // 🛑 NOUVELLE DÉPENDANCE INJECTÉE

        [ObservableProperty]
        private ObservableCollection<Note> notes;

        [ObservableProperty]
        private bool isRefreshing;

        // 🎯 CONSTRUCTEUR MIS À JOUR : Injection des deux services
        public VoirNotesViewModel(NoteManager noteManager, ISyncService syncService)
        {
            _noteManager = noteManager;
            _syncService = syncService;
            Notes = new ObservableCollection<Note>();
        }

        [RelayCommand]
        private async Task ChargerNotes()
        {
            IsRefreshing = true;
            try
            {
                Notes.Clear();

                // 1. 🚀 Chargement des notes depuis le Web
                var remoteNotes = await _syncService.GetRemoteNotesAsync();

                if (remoteNotes != null)
                {
                    foreach (var note in remoteNotes)
                    {
                        Notes.Add(note);
                    }
                }

                // 2. Chargement des notes locales (à ajouter ou à fusionner)
                var localNotes = await _noteManager.GetAllNotesAsync();
                // Ici, nous ajoutons simplement les notes locales si elles ne sont pas déjà dans la collection
                // (une logique de fusion plus complexe serait nécessaire pour les applications réelles)

                foreach (var note in localNotes.Where(ln => remoteNotes == null || remoteNotes.All(rn => rn.Id != ln.Id)))
                {
                    Notes.Add(note);
                }

                if (Notes.Count == 0)
                {
                    await Shell.Current.DisplayAlert("Info", "Aucune note trouvée, ni en local ni sur le serveur.", "OK");
                }
            }
            catch (Exception ex)
            {
                // Afficher une erreur si la connexion a échoué
                await Shell.Current.DisplayAlert("Erreur de synchronisation",
                                                 $"Impossible de charger les notes: {ex.Message}", "OK");
            }
            finally
            {
                IsRefreshing = false;
            }
        }

        // [RelayCommand] pour supprimer une note (manquant dans votre code initial, ajouté pour la complétude)
        // private async Task SupprimerNote(Note note) { ... }

        [RelayCommand]
        private async Task Retour()
        {
            // Retour à la page principale de l'application
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}