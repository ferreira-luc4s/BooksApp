using BooksApp.Models;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BooksApp
{
    public partial class Livrospage : ContentPage
    {
        private List<Livro> _todosLivros;

        public Livrospage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await CarregarLivros();
        }

        private async Task CarregarLivros()
        {
            _todosLivros = await App.LivroDatabase.GetLivrosAsyncComRelacionamentos();
            livrosCollectionView.ItemsSource = _todosLivros;
        }

        private async void Onclickedinserirlivro(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new inserirlivros());
        }

        private async void OnEditarClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var livro = (Livro)button.BindingContext;

            await Navigation.PushAsync(new EditarLivros(livro));
        }

        private async void OnExcluirClicked(object sender, EventArgs e)
        {
            var button = (Button)sender;
            var livro = (Livro)button.BindingContext;

            bool confirm = await DisplayAlert("Confirmar", $"Deseja excluir o livro '{livro.LivNome}'?", "Sim", "Cancelar");
            if (confirm)
            {
                await App.LivroDatabase.DeleteLivroAsync(livro);
                await CarregarLivros();
            }
        }

        private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
        {
            string texto = e.NewTextValue?.ToLower() ?? "";

            livrosCollectionView.ItemsSource = _todosLivros
                .Where(l => l.LivNome.ToLower().Contains(texto) ||
                            l.LivISBN.ToLower().Contains(texto) ||
                            l.NomeAutor.ToLower().Contains(texto) ||
                            l.NomeEditora.ToLower().Contains(texto))
                .ToList();
        }
    }
}
