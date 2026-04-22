namespace SportFlow.Views;

public partial class Header : ContentView
{
    public Header()
    {
        InitializeComponent();
        BindingContext = Clases.Sesion.UsuarioActual;
    }
}