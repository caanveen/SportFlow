using SportFlow.Clases;
using SportFlow.Services;

namespace SportFlow.Views;

public partial class DetalleInstructorPage : ContentPage
{
    private Instructor _instructor;

    public DetalleInstructorPage(Instructor instructor)
    {
        InitializeComponent();
        _instructor = instructor;
        BindingContext = instructor;
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnEliminarClicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert(
            "Eliminar",
            $"¿Eliminar a {_instructor.Nombre}?",
            "Sí",
            "Cancelar");

        if (confirmar)
        {
            DataInstructor.ListaInstructores.Remove(_instructor);

            // 🔥 quitarlo de las actividades
            foreach (var act in DataService.Actividades)
            {
                if (act.InstructorAsignado == _instructor)
                    act.InstructorAsignado = null;
            }

            await Navigation.PopAsync();
        }
    }

    private async void OnEditarClicked(object sender, EventArgs e)
    {
        // Reutilizas tu misma página de creación 👇
        await Navigation.PushAsync(new Instructores(_instructor));
    }
}