using NotesApp.Model.Entities;

namespace NotesApp.Infrastructure.Persistance
{
    public interface IDAONote
    {
        Task<List<Note>> GetAllNotesAsync();
        Task<int> AddNoteAsync(Note note);
       
    }
}