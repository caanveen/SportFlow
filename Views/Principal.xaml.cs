using SportFlow.Clases;

namespace SportFlow.Views;

public partial class Principal : TabbedPage
{
    public Principal()
    {
        InitializeComponent();
        BindingContext = Sesion.UsuarioActual;
    }
}