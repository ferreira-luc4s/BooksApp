namespace BooksApp;

public partial class excluirlivro : ContentPage
{
	public excluirlivro()
	{
		InitializeComponent();
	}

    private async void Onclickedvoltarlivro(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Livrospage());
    }
}