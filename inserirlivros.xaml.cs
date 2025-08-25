using System;
using Microsoft.Maui.Controls;
using BooksApp.Models;

namespace BooksApp
{
    public partial class inserirlivros : ContentPage
    {
        public inserirlivros()
        {
            InitializeComponent();
            CarregarAutoresEditoras();
        }

        private async void CarregarAutoresEditoras()
        {
            var autores = await App.AutorDatabase.GetAutoresAsync();
            pickerAutor.ItemsSource = autores;
            pickerAutor.ItemDisplayBinding = new Binding("AutNome");

            var editoras = await App.EditoraDatabase.GetEditorasAsync();
            pickerEditora.ItemsSource = editoras;
            pickerEditora.ItemDisplayBinding = new Binding("Nome");
        }

        private async void Onclickedvoltarlivro(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnSalvarlivroClicked(object sender, EventArgs e)
        {
            if (!int.TryParse(etranodepublicacao.Text, out int anoPublicacao))
            {
                await DisplayAlert("Erro", "Ano de publicação inválido", "OK");
                return;
            }

            if (pickerAutor.SelectedItem is not Autor autorSelecionado)
            {
                await DisplayAlert("Erro", "Selecione um autor", "OK");
                return;
            }

            if (pickerEditora.SelectedItem is not Editora editoraSelecionada)
            {
                await DisplayAlert("Erro", "Selecione uma editora", "OK");
                return;
            }

            var livro = new Livro
            {
                LivNome = etrNomelivro.Text,
                LivAnoPublicacao = anoPublicacao,
                LivISBN = etrISBN.Text,
                LivObservacoes = etrobservacoeslivro.Text,
                AutId = autorSelecionado.AutId,
                EdiId = editoraSelecionada.EdiId
            };

            await App.LivroDatabase.SaveLivroAsync(livro);
            await DisplayAlert("Sucesso", "Livro salvo com sucesso!", "OK");
            await Navigation.PopAsync();
        }
    }
}
