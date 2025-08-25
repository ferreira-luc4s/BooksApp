using BooksApp.Models;

namespace BooksApp;

public partial class autorespage : ContentPage
{
    private List<Autor> _todosAutores;

    public autorespage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarAutores();
    }

    private async Task CarregarAutores()
    {
        _todosAutores = await App.AutorDatabase.GetAutoresAsync();
        autoresCollectionView.ItemsSource = _todosAutores;
    }

    private async void OnInserirAutorClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new InserirAutores());
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var autor = (Autor)button.BindingContext;
        await Navigation.PushAsync(new editarautor(autor));
    }

    private async void OnExcluirClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var autor = (Autor)button.BindingContext;

        var confirm = await DisplayAlert("Confirmar", $"Excluir {autor.AutNome}?", "Sim", "Cancelar");
        if (confirm)
        {
            await App.AutorDatabase.DeleteAutorAsync(autor);
            await CarregarAutores();
        }
    }

    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        var texto = e.NewTextValue.ToLower();
        autoresCollectionView.ItemsSource = _todosAutores
            .Where(a => a.AutNome.ToLower().Contains(texto) || a.AutPseudonimo.ToLower().Contains(texto))
            .ToList();
    }
}
