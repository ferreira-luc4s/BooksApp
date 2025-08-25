using SQLite;
using BooksApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BooksApp.Data
{
    public class EditoraDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public EditoraDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Editora>().Wait();
        }

        // Retorna todas as editoras
        public Task<List<Editora>> GetEditorasAsync() =>
            _database.Table<Editora>().ToListAsync();

        // Salva (insere ou atualiza) uma editora
        public Task<int> SaveEditoraAsync(Editora editora) =>
            editora.EdiId != 0 ? _database.UpdateAsync(editora) : _database.InsertAsync(editora);

        // Exclui uma editora
        public Task<int> DeleteEditoraAsync(Editora editora) =>
            _database.DeleteAsync(editora);

        // Retorna uma editora pelo ID
        public Task<Editora> GetEditoraByIdAsync(int id) =>
            _database.Table<Editora>().FirstOrDefaultAsync(e => e.EdiId == id);
    }
}
