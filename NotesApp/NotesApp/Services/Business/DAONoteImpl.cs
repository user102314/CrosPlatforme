using NotesApp.Infrastructure.Persistance;
using NotesApp.Model.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
namespace NotesApp.Services.Business
{
    public class DAONoteImpl : IDAONote
    {
        private readonly ContextDAO _contextDAO;

        public DAONoteImpl(ContextDAO contextDAO)
        {
            _contextDAO = contextDAO;
        }

        public async Task<List<Note>> GetAllNotesAsync()
        {
           
            var db = await _contextDAO.GetDatabaseAsync();

            return await db.Table<Note>()
                           .OrderByDescending(n => n.DateCreation)
                           .ToListAsync();
        }

        public async Task<int> AddNoteAsync(Note note)
        {
            var db = await _contextDAO.GetDatabaseAsync();

            return await db.InsertAsync(note);
        }

       
    }
}