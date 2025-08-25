using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using BooksApp.Models;

namespace BooksApp
{
    public partial class editoraspage : ContentPage
    {
        private List<Editora> todasEditoras;

        public editoraspage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CarregarEditoras();
        }

        private async void CarregarEditoras()
        {
            try
            {

                todasEditoras = await App.EditoraDatabase.GetEditorasAsync();
                editorasCollectionView.ItemsSource = todasEditoras;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Erro ao carregar editoras: {ex.Message}", "OK");
            }
        }

        private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            var termo = e.NewTextValue?.ToLower() ?? "";

            var filtradas = todasEditoras
                .Where(ed => ed.Nome.ToLower().Contains(termo))
                .ToList();

            editorasCollectionView.ItemsSource = filtradas;
        }

        private async void Onclickedinserireditora(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new inserireditora());
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var editora = (Editora)button.BindingContext;
            await Navigation.PushAsync(new Editareditora(editora));
        }

        private async void OnExcluirClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var editora = (Editora)button.BindingContext;

            var confirm = await DisplayAlert("Confirmar Exclusão", $"Deseja excluir \"{editora.Nome}\"?", "Sim", "Cancelar");
            if (confirm)
            {

                await App.EditoraDatabase.DeleteEditoraAsync(editora);
                await DisplayAlert("Sucesso", "Editora excluída com sucesso!", "OK");
                CarregarEditoras(); 
            }
        }
    }
}
