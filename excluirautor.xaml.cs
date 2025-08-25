namespace BooksApp;

public partial class excluirautor : ContentPage
{
	public excluirautor()
	{
		InitializeComponent();
	}

    private async void Onclickedvoltarautor(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new autorespage());
    }
}