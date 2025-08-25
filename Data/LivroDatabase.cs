using SQLite;
using BooksApp.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class LivroDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public LivroDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<Livro>().Wait();
    }

    public Task<List<Livro>> GetLivrosAsync() =>
        _database.Table<Livro>().ToListAsync();

 
    public async Task<List<Livro>> GetLivrosAsyncComRelacionamentos()
    {
        var livros = await _database.Table<Livro>().ToListAsync();
        var autores = await _database.Table<Autor>().ToListAsync();
        var editoras = await _database.Table<Editora>().ToListAsync();

        foreach (var livro in livros)
        {
            livro.NomeAutor = autores.FirstOrDefault(a => a.AutId == livro.AutId)?.AutNome ?? "Autor desconhecido";
            livro.NomeEditora = editoras.FirstOrDefault(e => e.EdiId == livro.EdiId)?.Nome ?? "Editora desconhecida";
        }

        return livros;
    }

    public Task<int> SaveLivroAsync(Livro livro) =>
        livro.LivId != 0 ? _database.UpdateAsync(livro) : _database.InsertAsync(livro);

    public Task<int> DeleteLivroAsync(Livro livro) =>
        _database.DeleteAsync(livro);
}
