namespace BooksApp;

public partial class excluireditora : ContentPage
{
	public excluireditora()
	{
		InitializeComponent();
	}
    private async void Onclickedvoltareditora(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new editoraspage());
    }
}