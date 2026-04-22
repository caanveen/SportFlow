using SportFlow.Clases;
using SportFlow.Services;

namespace SportFlow.Views;

public partial class InstructoresPage : ContentPage
{
    public InstructoresPage()
    {
        InitializeComponent();

        // 🔥 ENLAZAMOS LA LISTA
        ListaInstructores.ItemsSource = DataInstructor.ListaInstructores;
    }

    private async void OnCrearInstructorClicked(object sender, EventArgs e)
    {
        // 🔥 NAVEGAR AL FORMULARIO
        await Navigation.PushAsync(new Instructores());
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // 🔥 FORZAR REFRESCO
        ListaInstructores.ItemsSource = null;
        ListaInstructores.ItemsSource = DataInstructor.ListaInstructores;
    }

    private async void OnInstructorTapped(object sender, TappedEventArgs e)
    {
        var instructor = e.Parameter as Instructor;

        if (instructor != null)
        {
            await Navigation.PushAsync(new DetalleInstructorPage(instructor));
        }
    }
}