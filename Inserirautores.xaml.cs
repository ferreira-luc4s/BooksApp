using BooksApp.Models;

namespace BooksApp;

public partial class InserirAutores : ContentPage
{
    public InserirAutores()
    {
        InitializeComponent();
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        var autor = new Autor
        {
            AutNome = etrNomeautor.Text,
            AutPseudonimo = etrPseudonimoautor.Text,
            AutObservacoes = etrobservacoesautor.Text
        };

        await App.AutorDatabase.SaveAutorAsync(autor);
        await DisplayAlert("Sucesso", "Autor salvo com sucesso!", "OK");
        await Navigation.PopAsync();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
