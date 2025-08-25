using BooksApp.Models;

namespace BooksApp;

public partial class UsuariosPage : ContentPage
{
    private List<Usuario> todosUsuarios;

    public UsuariosPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        todosUsuarios = await App.UsuarioDatabase.GetUsuariosAsync();
        usuariosCollectionView.ItemsSource = todosUsuarios;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var termo = e.NewTextValue?.ToLower() ?? "";
        var filtrados = todosUsuarios
            .Where(u => u.Nome.ToLower().Contains(termo))
            .ToList();

        usuariosCollectionView.ItemsSource = filtrados;
    }

    private async void OnNovoUsuarioClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new InserirUsuario());
    }

    private async void OnUsuarioSelecionado(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Usuario usuarioSelecionado)
        {
            await Navigation.PushAsync(new InserirUsuario(usuarioSelecionado));
            usuariosCollectionView.SelectedItem = null;
        }
    }
}
