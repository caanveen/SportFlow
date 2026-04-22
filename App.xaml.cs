using Microsoft.Extensions.DependencyInjection;
using SportFlow.Views;

namespace SportFlow
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            SportFlow.Services.DataSocio.InicializarVinculos();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new LoadPage());
        }
    }
}