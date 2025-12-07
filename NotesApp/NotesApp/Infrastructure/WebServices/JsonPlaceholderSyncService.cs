// Fichier : Infrastructure/WebServices/JsonPlaceholderSyncService.cs

using NotesApp.Services.Business;
using NotesApp.Model.Entities;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net.Mime;

// Assurez-vous d'avoir la référence vers l'interface
namespace NotesApp.Infrastructure.WebServices
{
    // Note : Pour cet exemple, nous allons adapter la classe fournie 
    // pour implémenter l'interface ISyncService.
    public class JsonPlaceholderSyncService : ISyncService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://jsonplaceholder.typicode.com";

        public JsonPlaceholderSyncService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(BaseUrl);
        }

        // Implémentation de ISyncService.GetRemoteNotesAsync
        public async Task<List<Note>> GetRemoteNotesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/posts");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    // Désérialiser vers la classe Note du Model
                    // Il est supposé que la structure de Note correspond au 'Post'
                    return JsonSerializer.Deserialize<List<Note>>(json);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erreur GetRemoteNotes: {ex.Message}");
            }
            return new List<Note>();
        }

        // Implémentation de ISyncService.CreateRemoteNoteAsync
        public async Task<Note> CreateRemoteNoteAsync(Note note)
        {
            try
            {
                var json = JsonSerializer.Serialize(note);
                var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

                var response = await _httpClient.PostAsync("/posts", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    // Le service renvoie la note avec le nouvel Id
                    return JsonSerializer.Deserialize<Note>(responseJson);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erreur CreateRemoteNote: {ex.Message}");
            }
            return null;
        }

        // Méthodes pour PUT et DELETE (à ajouter pour une implémentation complète)
        public async Task<bool> UpdateRemoteNoteAsync(Note note)
        {
            try
            {
                var json = JsonSerializer.Serialize(note);
                var content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json);

                // Simuler PUT /posts/1
                var response = await _httpClient.PutAsync($"/posts/{note.Id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erreur UpdateRemoteNote: {ex.Message}");
            }
            return false;
        }

        public async Task<bool> DeleteRemoteNoteAsync(int noteId)
        {
            try
            {
                // Simuler DELETE /posts/1
                var response = await _httpClient.DeleteAsync($"/posts/{noteId}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erreur DeleteRemoteNote: {ex.Message}");
            }
            return false;
        }


        // Implémentation de ISyncService.GetUserProfileAsync (fournie dans l'énoncé)
        public async Task<object> GetUserProfileAsync(int userId = 1)
        {
            // La logique fournie est correcte et peut être utilisée ici.
            // On retourne object car la structure utilisateur n'est pas définie dans l'énoncé.
            try
            {
                var response = await _httpClient.GetAsync($"/users/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    // On pourrait créer une classe User si nécessaire, ici on utilise object
                    return JsonSerializer.Deserialize<object>(json);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Erreur GetUserProfile: {ex.Message}");
            }
            return null;
        }
    }
}