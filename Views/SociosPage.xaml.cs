using SportFlow.Clases;
using SportFlow.Services;

namespace SportFlow.Views;

public partial class SociosPage : ContentPage
{
    public SociosPage()
    {
        InitializeComponent();
        // Conectamos la lista al servicio estático
        SociosList.ItemsSource = DataSocio.ListaSocios;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Mantenemos tu lógica para el Header
        if (this.Parent is TabbedPage parent && parent is Principal principal)
        {
            // Asumiendo que Sesion.UsuarioActual es donde guardas al admin que entró
            BindingContext = Sesion.UsuarioActual;
        }
    }

    private async void OnAddSocioClicked(object sender, EventArgs e)
    {
        // Navega a la página de creación
        await Navigation.PushAsync(new NuevoSocioPage());
    }

    private async void OnSocioTapped(object sender, TappedEventArgs e)
    {
        var socio = e.Parameter as Socio;
        if (socio != null)
        {
            await Navigation.PushAsync(new DetalleSocioPage(socio));
        }
    }
    private async void OnEliminarSocioClicked(object sender, EventArgs e)
    {
        var boton = (Button)sender;
        var socio = (Socio)boton.CommandParameter;

        bool confirmar = await DisplayAlert("Eliminar", $"¿Dar de baja a {socio.Nombre}?", "Sí, eliminar", "Cancelar");

        if (confirmar)
        {
            // Quitar de la lista principal
            SportFlow.Services.DataSocio.ListaSocios.Remove(socio);

            // Quitar de las actividades para actualizar contadores
            foreach (var act in SportFlow.Services.DataService.Actividades)
            {
                if (act.Inscritos.Contains(socio))
                    act.Inscritos.Remove(socio);
            }
        }
    }

    private async void OnEditarSocioClicked(object sender, EventArgs e)
    {
        var boton = (Button)sender;
        var socioAEditar = (Socio)boton.CommandParameter;

        // Navegamos a la página de registro, pero pasándole el socio
        // Tip: Tendrás que ajustar el constructor de NuevoSocioPage para recibir un Socio opcional
        await Navigation.PushAsync(new NuevoSocioPage(socioAEditar));
    }
}