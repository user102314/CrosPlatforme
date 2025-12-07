// Fichier : Services/Business/ISyncService.cs

using NotesApp.Model.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NotesApp.Services.Business
{
    // Interface pour la synchronisation avec le service Web
    public interface ISyncService
    {
        // Récupère toutes les notes depuis le service Web
        Task<List<Note>> GetRemoteNotesAsync();

        // Envoie une nouvelle note au service Web
        Task<Note> CreateRemoteNoteAsync(Note note);

        // Mettre à jour une note existante sur le service Web
        Task<bool> UpdateRemoteNoteAsync(Note note);

        // Supprimer une note sur le service Web
        Task<bool> DeleteRemoteNoteAsync(int noteId);

        // Récupère le profil utilisateur
        Task<object> GetUserProfileAsync(int userId = 1);
    }
}