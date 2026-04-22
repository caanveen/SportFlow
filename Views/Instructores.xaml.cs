using SportFlow.Clases;
using SportFlow.Services;
using System.Linq;

namespace SportFlow.Views;

public partial class Instructores : ContentPage
{
    // Esta variable es la clave: si es null, creamos; si tiene datos, editamos.
    private Instructor _instructorAEditar = null;

    public Instructores()
    {
        InitializeComponent();
        CargarPickers();
    }

    public Instructores(Instructor instructor)
    {
        InitializeComponent();
        CargarPickers();

        // Guardamos la referencia del instructor que recibimos
        _instructorAEditar = instructor;

        // Rellenar los campos con los datos
        EntryId.Text = instructor.Id.ToString();
        EntryId.IsEnabled = false; // No editar la cédula de uno existente
        EntryNombre.Text = instructor.Nombre;
        EntryEmail.Text = instructor.Email;
        EntryTelefono.Text = instructor.Telefono;
        EntryEspecialidad.Text = instructor.Especialidad;

        // Seleccionar las clases en los Pickers
        if (instructor.ClasesAsignadas != null)
        {
            if (instructor.ClasesAsignadas.Count > 0)
                PickerClase1.SelectedItem = instructor.ClasesAsignadas[0];
        }
    }

    private void CargarPickers()
    {
        var clases = DataService.Actividades
            .Select(a => a.Nombre)
            .ToList();

        PickerClase1.ItemsSource = clases;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (this.Parent is TabbedPage parent && parent is Principal)
        {
            BindingContext = Sesion.UsuarioActual;
        }
    }

    private async void OnGuardarInstructorClicked(object sender, EventArgs e)
    {
        // 🔴 VALIDAR CAMPOS VACÍOS
        if (string.IsNullOrWhiteSpace(EntryId.Text) ||
            string.IsNullOrWhiteSpace(EntryNombre.Text) ||
            string.IsNullOrWhiteSpace(EntryEmail.Text) ||
            string.IsNullOrWhiteSpace(EntryTelefono.Text))
        {
            await DisplayAlert("Error", "Completa todos los campos obligatorios", "OK");
            return;
        }

        if (!int.TryParse(EntryId.Text, out int cedula))
        {
            await DisplayAlert("Error", "Cédula inválida", "OK");
            return;
        }

        // 🔴 VALIDAR DUPLICADO (Solo si es un instructor nuevo)
        if (_instructorAEditar == null)
        {
            bool existe = DataInstructor.ListaInstructores.Any(i => i.Id == cedula);
            if (existe)
            {
                await DisplayAlert("Error", "Ya existe un instructor con esa cédula", "OK");
                return;
            }
        }


        // 🔥 LÓGICA DE ASIGNACIÓN (CREAR O EDITAR)
        Instructor instructor;
        string mensajeExito;

        if (_instructorAEditar == null)
        {
            // Es nuevo
            instructor = new Instructor();
            instructor.Id = cedula;
            DataInstructor.ListaInstructores.Add(instructor);
            mensajeExito = "Instructor creado correctamente";
        }
        else
        {
            // Es edición
            instructor = _instructorAEditar;
            mensajeExito = "Instructor actualizado correctamente";
        }

        // Actualizamos los datos del objeto (para ambos casos)
        instructor.Nombre = EntryNombre.Text;
        instructor.Email = EntryEmail.Text;
        instructor.Telefono = EntryTelefono.Text;
        instructor.Especialidad = EntryEspecialidad.Text;

        // 🔥 CLASES SELECCIONADAS
        var clasesSeleccionadas = new List<string>();
        if (PickerClase1.SelectedItem != null)
            clasesSeleccionadas.Add(PickerClase1.SelectedItem.ToString());

        instructor.ClasesAsignadas = clasesSeleccionadas;

        // 🔥 ASIGNAR INSTRUCTOR A LAS ACTIVIDADES (Limpiar anterior y poner nuevo)
        foreach (var nombreClase in clasesSeleccionadas)
        {
            var actividad = DataService.Actividades
                .FirstOrDefault(a => a.Nombre == nombreClase);

            if (actividad != null)
            {
                actividad.InstructorAsignado = instructor;
            }
        }

        await DisplayAlert("Éxito", mensajeExito, "OK");
        await Navigation.PopAsync();
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}