using System;
using Microsoft.Maui.Controls;
using BooksApp.Models;

namespace BooksApp
{
    public partial class Editareditora : ContentPage
    {
        private Editora _editora;

        public Editareditora(Editora editora)
        {
            InitializeComponent();
            _editora = editora;

            nomeEntry.Text = _editora.Nome;
            siglaEntry.Text = _editora.Sigla;
            observacoesEditor.Text = _editora.Observacoes;
        }

        private async void OnSalvarClicked(object sender, EventArgs e)
        {
            _editora.Nome = nomeEntry.Text;
            _editora.Sigla = siglaEntry.Text;
            _editora.Observacoes = observacoesEditor.Text;

            try
            {
                await App.EditoraDatabase.SaveEditoraAsync(_editora);
                await DisplayAlert("Sucesso", "Editora atualizada com sucesso!", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Erro ao atualizar: {ex.Message}", "OK");
            }
        }

        private async void Onclickedvoltareditora(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
