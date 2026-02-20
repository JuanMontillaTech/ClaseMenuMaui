using MenuRestaurante.Models;
using System.Threading.Tasks;

namespace MenuRestaurante.Views;

public partial class PlatosPage : ContentPage
{
	public PlatosPage()
	{
		InitializeComponent();
		PlatosList.ItemsSource = new List<Producto>
		{
			 new Producto { Nombre = "Pechuga a la plancha" , Precio = 250 },
             new Producto { Nombre = "Pasta Algredo" , Precio = 300 },
             new Producto { Nombre =  "Hamburguesa Doble" , Precio = 350 }, 
          

		};



    }

    private async void PlatosList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {

        var producto = e.CurrentSelection.FirstOrDefault() as Producto;
        
        if (producto == null) return;

        string numero = "18293087380";

        string mensaje = $"Hola, quiero ordenar:\n Producto: {producto.Nombre} \nPrecio: RD${producto.Precio}";

        string mensajeCodificado = Uri.EscapeDataString(mensaje);

        string url = $"https://wa.me/{numero}?text={mensajeCodificado}";

        await Launcher.Default.OpenAsync(url);
        PlatosList.SelectedItem = null;



    }
}