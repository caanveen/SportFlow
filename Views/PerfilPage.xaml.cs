using SportFlow.Clases;
using static SportFlow.Views.Principal;

namespace SportFlow.Views;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
        BindingContext = Clases.Sesion.UsuarioActual;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        var parent = this.Parent as TabbedPage;

        if (parent is Principal principal)
        {
            BindingContext = Sesion.UsuarioActual;
        }
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        // 1. Confirmar con el usuario
        bool respuesta = await DisplayAlert("Cerrar Sesión",
            "¿Estás seguro de que quieres salir?", "Sí", "No");

        if (respuesta)
        {
            // 2. Limpiar los datos del usuario actual
            Sesion.UsuarioActual = null;

            // 3. Redirigir a la página de Login
            // Usamos Navigation.PushAsync o cambiamos la MainPage
            // Si tu Login es la página inicial, lo mejor es resetear la pila:
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}