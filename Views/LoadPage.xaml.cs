using Microsoft.Maui.Controls;
namespace SportFlow.Views;

public partial class LoadPage : ContentPage
{
    public LoadPage()
    {
        InitializeComponent();
        IniciarApp();
    }

    private async void IniciarApp()
    {
        var animation = new Animation(v => ImgLogo.Scale = v, 1.0, 1.2, Easing.SinIn);

        animation.Commit(this, "LogoScale", 16, 1000, finished: async (v, c) =>
        {
            await ImgLogo.ScaleTo(1.0, 500); // Regresa al tamaño original
        });

        await Task.Delay(4000);
        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }
}