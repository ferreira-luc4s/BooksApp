using System;
using System.IO;
using BooksApp.Data;

namespace BooksApp;

public partial class App : Application
{
    public static UsuarioDatabase UsuarioDatabase { get; private set; }
    public static EditoraDatabase EditoraDatabase { get; private set; }
    public static AutorDatabase AutorDatabase { get; private set; }

    private static LivroDatabase _livroDatabase;
    public static LivroDatabase LivroDatabase

    {
        get
        {
            if (_livroDatabase == null)
            {
                string dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "BDBthebooks.db");
                _livroDatabase = new LivroDatabase(dbPath);
            }
            return _livroDatabase;
        }
    }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BDBthebooks.db");

        EditoraDatabase = new EditoraDatabase(dbPath);
        AutorDatabase = new AutorDatabase(dbPath);
        UsuarioDatabase = new UsuarioDatabase(dbPath);


        MainPage = new AppShell();
    }
}
