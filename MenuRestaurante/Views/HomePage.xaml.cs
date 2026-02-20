namespace MenuRestaurante.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

	private async void OnBebidasClicked(object sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//BebidasPage");
	}
    private async void OnPlatosClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//PlatosPage");
    }
}