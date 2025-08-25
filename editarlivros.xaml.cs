using BooksApp.Models;
using System;
using System.Linq;
using Microsoft.Maui.Controls;

namespace BooksApp
{
    public partial class EditarLivros : ContentPage
    {
        private Livro livroEditando;

        public EditarLivros(Livro livro)
        {
            InitializeComponent();
            livroEditando = livro;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            var autores = await App.AutorDatabase.GetAutoresAsync();
            var editoras = await App.EditoraDatabase.GetEditorasAsync();

            autorPicker.ItemsSource = autores;
            editoraPicker.ItemsSource = editoras;

            autorPicker.SelectedItem = autores.FirstOrDefault(a => a.AutId == livroEditando.AutId);
            editoraPicker.SelectedItem = editoras.FirstOrDefault(e => e.EdiId == livroEditando.EdiId);

            etrNomelivro.Text = livroEditando.LivNome;
            etranodepublicacao.Text = livroEditando.LivAnoPublicacao.ToString();
            etrISBN.Text = livroEditando.LivISBN;
            etrobservacoeslivro.Text = livroEditando.LivObservacoes;
        }

        private async void Onclickedvoltarlivro(object sender, EventArgs e)
        {
            await Navigation.PopAsync(); 
        }

        private async void OnSalvarClicked(object sender, EventArgs e)
        {
            if (!int.TryParse(etranodepublicacao.Text, out int anoPublicacao))
            {
                await DisplayAlert("Erro", "Ano de publicação inválido", "OK");
                return;
            }

            livroEditando.LivNome = etrNomelivro.Text;
            livroEditando.LivAnoPublicacao = anoPublicacao;
            livroEditando.LivISBN = etrISBN.Text;
            livroEditando.LivObservacoes = etrobservacoeslivro.Text;

            if (autorPicker.SelectedItem is Autor autorSelecionado)
                livroEditando.AutId = autorSelecionado.AutId;

            if (editoraPicker.SelectedItem is Editora editoraSelecionada)
                livroEditando.EdiId = editoraSelecionada.EdiId;

            await App.LivroDatabase.SaveLivroAsync(livroEditando);
            await DisplayAlert("Sucesso", "Livro atualizado com sucesso!", "OK");
            await Navigation.PopAsync();
        }
    }
}
