using SQLite;
using NotesApp.Model.Entities;
using System.IO;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace NotesApp.Infrastructure.Persistance
{
    public class ContextDAO
    {
        private const string DatabaseFilename = "Notes.db3";
        private const SQLiteOpenFlags Flags =
            SQLiteOpenFlags.ReadWrite |
            SQLiteOpenFlags.Create |
            SQLiteOpenFlags.SharedCache;

        private static string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

        static readonly Lazy<SQLiteAsyncConnection> lazyInitializer = new Lazy<SQLiteAsyncConnection>(() =>
        {
            return new SQLiteAsyncConnection(DatabasePath, Flags);
        });

        public static SQLiteAsyncConnection Database => lazyInitializer.Value;

        private Task InitializationTask { get; set; }

        public ContextDAO()
        {
            
            InitializationTask = InitializeAsync();
        }

        async Task InitializeAsync()
        {
            try
            {
                // Vérification de l'existence des tables
                // .TableMappings est l'appel le plus sûr pour vérifier si la table existe sans la créer.
                if (!Database.TableMappings.Any(m => m.MappedType.Name == typeof(Note).Name))
                {
                    await Database.CreateTablesAsync(SQLite.CreateFlags.None, typeof(Note)).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                // Loguer l'erreur pour le débogage. Si cela échoue, l'application peut planter
                // lorsque NoteManager essaie d'utiliser la BD.
                System.Diagnostics.Debug.WriteLine($"ERREUR DAO Context lors de l'initialisation: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Retourne la connexion asynchrone à la base de données et garantit qu'elle est initialisée.
        /// </summary>
        public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            // Attendre la fin de la tâche d'initialisation si elle est toujours en cours.
            // Ceci garantit que les tables existent avant la première utilisation.
            if (InitializationTask != null)
            {
                await InitializationTask;
                InitializationTask = null; // Optionnel : ne plus attendre après la première fois
            }

            return Database;
        }

        // Toutes les méthodes d'accès aux données (CRUD) dans vos classes DAO (DAONoteImpl)
        // doivent maintenant appeler GetDatabaseAsync() pour obtenir la connexion.
        // Exemple: var db = await contextDAO.GetDatabaseAsync();
    }
}