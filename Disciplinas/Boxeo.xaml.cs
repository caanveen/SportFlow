using SportFlow.Services;
using SportFlow.Clases;
using System.Linq;

namespace SportFlow.Disciplinas;

public partial class Boxeo : ContentPage
{
    public Boxeo(Actividad actividad)
    {
        InitializeComponent();
        BindingContext = actividad;
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count > 1)
            await Navigation.PopAsync();
    }
}