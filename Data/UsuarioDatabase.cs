using SQLite;
using BooksApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BooksApp.Data
{
    public class UsuarioDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public UsuarioDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Usuario>().Wait();
        }

        public Task<List<Usuario>> GetUsuariosAsync() =>
            _database.Table<Usuario>().ToListAsync();

        public Task<int> SaveUsuarioAsync(Usuario usuario) =>
            usuario.Id != 0 ? _database.UpdateAsync(usuario) : _database.InsertAsync(usuario);

        public Task<List<Usuario>> SearchUsuariosAsync(string termo) =>
            _database.Table<Usuario>()
                     .Where(u => u.Nome.ToLower().Contains(termo.ToLower()))
                     .ToListAsync();
    }
}
