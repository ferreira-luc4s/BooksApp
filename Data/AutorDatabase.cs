using SQLite;
using BooksApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BooksApp.Data
{
    public class AutorDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public AutorDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Autor>().Wait();
        }

        // Retorna todos os autores
        public Task<List<Autor>> GetAutoresAsync() =>
            _database.Table<Autor>().ToListAsync();

        // Salva (insere ou atualiza) um autor
        public Task<int> SaveAutorAsync(Autor autor) =>
            autor.AutId != 0 ? _database.UpdateAsync(autor) : _database.InsertAsync(autor);

        // Exclui um autor
        public Task<int> DeleteAutorAsync(Autor autor) =>
            _database.DeleteAsync(autor);

        // Retorna um autor pelo ID
        public Task<Autor> GetAutorByIdAsync(int id) =>
            _database.Table<Autor>().FirstOrDefaultAsync(a => a.AutId == id);
    }
}
