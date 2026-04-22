using Microsoft.Maui.Handlers;
using SportFlow.Clases;
using static SportFlow.Views.Principal;

namespace SportFlow.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();

        EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.Background = null;
#endif
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        mainContainer.Opacity = 0;
        mainContainer.TranslationY = 40;

        var animation = new Animation();

        animation.Add(0, 1, new Animation(v => mainContainer.Opacity = v, 0, 1));
        animation.Add(0, 1, new Animation(v => mainContainer.TranslationY = v, 40, 0));

        var tcs = new TaskCompletionSource<bool>();

        animation.Commit(this, "PageEnter", 16, 400, Easing.CubicOut, (v, c) =>
        {
            tcs.SetResult(true);
        });

        await tcs.Task;
    }

    private Task AnimarSalida()
    {
        var tcs = new TaskCompletionSource<bool>();

        var animation = new Animation();

        animation.Add(0, 1, new Animation(v => mainContainer.Opacity = v, 1, 0));

        animation.Add(0, 1, new Animation(v => mainContainer.TranslationY = v, 0, -40));

        animation.Commit(this, "PageExit", 16, 300, Easing.CubicIn, (v, c) =>
        {
            tcs.SetResult(true);
        });

        return tcs.Task;
    }


    private async void btnLogin_Clicked(object sender, EventArgs e)
    {
        string user = usuarioNew.Text;
        string pass = claveNew.Text;

        errorLabel.IsVisible = false;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            await MostrarError("Completa todos los campos");
            return;
        }

        if (user == "Admin" && pass == "1234")
        {
            await AnimarBoton(btnLogin);
            await AnimarSalida();

            Sesion.UsuarioActual = new Instructor
            {
                Id = 1067938125,
                Nombre = "Carlos",
                Email = "carlos@sportflow.com",
                Telefono = "3164578062",
                Especialidad = "General"
            };

            Application.Current.MainPage = new NavigationPage(new Principal());
        }
        else
        {
            await MostrarError("Usuario o contraseña incorrectos");
        }
    }

    private Task MostrarError(string mensaje)
    {
        errorLabel.Text = mensaje;
        errorLabel.Opacity = 0;
        errorLabel.IsVisible = true;

        var tcs = new TaskCompletionSource<bool>();

        var animation = new Animation(v =>
        {
            errorLabel.Opacity = v;
        }, 0, 1);

        animation.Commit(errorLabel, "FadeInError", 16, 300, finished: (v, c) =>
        {
            tcs.SetResult(true);
        });

        return tcs.Task;
    }

    private Task AnimarBoton(Button btn)
    {
        var tcs = new TaskCompletionSource<bool>();

        var animation = new Animation();

        animation.Add(0, 0.5, new Animation(v => btn.Scale = v, 1, 0.95));
        animation.Add(0.5, 1, new Animation(v => btn.Scale = v, 0.95, 1));

        animation.Commit(btn, "BtnPress", 16, 200, Easing.SinInOut, (v, c) =>
        {
            tcs.SetResult(true);
        });

        return tcs.Task;
    }
}