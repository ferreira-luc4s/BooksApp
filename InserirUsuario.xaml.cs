using BooksApp.Models;

namespace BooksApp;

public partial class InserirUsuario : ContentPage
{
    private Usuario usuarioEditando;

    public InserirUsuario(Usuario usuario = null)
    {
        InitializeComponent();

        if (usuario != null)
        {
            usuarioEditando = usuario;
            codigoLabel.Text = $"Código: {usuario.Id}";
            codigoLabel.IsVisible = true;
            nomeEntry.Text = usuario.Nome;
            senhaEntry.Text = usuario.Senha;
        }
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nomeEntry.Text) || string.IsNullOrWhiteSpace(senhaEntry.Text))
        {
            await DisplayAlert("Erro", "Preencha todos os campos.", "OK");
            return;
        }

        if (usuarioEditando == null)
            usuarioEditando = new Usuario();

        usuarioEditando.Nome = nomeEntry.Text;
        usuarioEditando.Senha = senhaEntry.Text;

        await App.UsuarioDatabase.SaveUsuarioAsync(usuarioEditando);
        await DisplayAlert("Sucesso", "Usuário salvo com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
