using NotesApp.Infrastructure.Persistance;
using NotesApp.Model.Entities;

namespace NotesApp.Model.Business
{
    public class NoteManager
    {
        private readonly IDAONote _daoNote;

        public NoteManager(IDAONote daoNote)
        {
            _daoNote = daoNote;
        }

        public async Task<List<Note>> GetAllNotesAsync()
        {
            return await _daoNote.GetAllNotesAsync();
        }

        

        public async Task<bool> AddNoteAsync(Note note)
        {
            if (string.IsNullOrWhiteSpace(note.Titre))
                return false;

            var result = await _daoNote.AddNoteAsync(note);
            return result > 0;
        }

        internal  Task<bool> DeleteNoteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}