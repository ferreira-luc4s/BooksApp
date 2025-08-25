namespace BooksApp;

public partial class Cadastrousuario : ContentPage
{
	public Cadastrousuario()
	{
		InitializeComponent();
	}
    private async void Onclickedvoltarcadastro(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }
}