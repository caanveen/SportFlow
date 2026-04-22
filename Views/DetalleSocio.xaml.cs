using SportFlow.Clases;
using SportFlow.Services;

namespace SportFlow.Views;

public partial class DetalleSocioPage : ContentPage
{
    public DetalleSocioPage(Socio socio)
    {
        InitializeComponent();
        BindingContext = socio; // Aquí ocurre la magia: la página se llena con los datos del socio tocado
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}