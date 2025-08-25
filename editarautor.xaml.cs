using BooksApp.Models;

namespace BooksApp;

public partial class editarautor : ContentPage
{
    private Autor _autor;

    public editarautor(Autor autor)
    {
        InitializeComponent();
        _autor = autor;

        etrNomeautor.Text = _autor.AutNome;
        etrPseudonimoautor.Text = _autor.AutPseudonimo;
        etrobservacoesautor.Text = _autor.AutObservacoes;
    }

    private async void OnSalvarautorClicked(object sender, EventArgs e)
    {
        _autor.AutNome = etrNomeautor.Text;
        _autor.AutPseudonimo = etrPseudonimoautor.Text;
        _autor.AutObservacoes = etrobservacoesautor.Text;

        await App.AutorDatabase.SaveAutorAsync(_autor);

        await DisplayAlert("Sucesso", "Autor atualizado com sucesso!", "OK");

        await Navigation.PopAsync();
    }

    private async void Onclickedvoltarautor(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
