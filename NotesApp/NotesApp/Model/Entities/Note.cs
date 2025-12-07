using SQLite;

namespace NotesApp.Model.Entities
{
    [SQLite.Table("Notes")]
    public class Note
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLite.MaxLength(200)]
        public string Titre { get; set; }

        public string Contenu { get; set; }

        public DateTime DateCreation { get; set; }

        public Note()
        {
            DateCreation = DateTime.Now;
        }
    }
}