using System;
using BooksApp.Models;

namespace BooksApp;

public partial class inserireditora : ContentPage
{
    public inserireditora()
    {
        InitializeComponent();
    }

    private async void OnClickedSalvarEditora(object sender, EventArgs e)
    {
        string nome = etrNomeeditora.Text?.Trim();
        string sigla = etrSiglaeditora.Text?.Trim();
        string obs = etrobservacoeseditora.Text?.Trim();

        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(sigla))
        {
            await DisplayAlert("Erro", "Nome e Sigla são obrigatórios.", "OK");
            return;
        }

        var novaEditora = new Editora
        {
            Nome = nome,
            Sigla = sigla,
            Observacoes = obs
        };

        try
        {
            await App.EditoraDatabase.SaveEditoraAsync(novaEditora);
            await DisplayAlert("Sucesso", "Editora salva com sucesso!", "OK");
            await Navigation.PopAsync(); 
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Falha ao salvar: {ex.Message}", "OK");
        }
    }

    private async void Onclickedvoltareditora(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); 
    }
}
