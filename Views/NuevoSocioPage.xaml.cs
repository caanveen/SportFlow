using SportFlow.Clases;
using SportFlow.Services;
using System.Linq;

namespace SportFlow.Views;

public partial class NuevoSocioPage : ContentPage
{
    private Socio _socioEdicion;

    public NuevoSocioPage()
    {
        InitializeComponent();
    }

    public NuevoSocioPage(Socio socio)
    {
        InitializeComponent();
        _socioEdicion = socio;

        Title = "Editar Socio";

        // 🔥 CARGAR DATOS (INCLUYE CÉDULA)
        EntryId.Text = socio.Id.ToString();
        EntryNombre.Text = socio.Nombre;
        EntryEmail.Text = socio.Email;
        PickerNivel.SelectedItem = socio.NivelMembresia;

        OnNivelChanged(null, null);

        if (socio.ClasesInscritas.Count > 0) PickerClase1.SelectedItem = socio.ClasesInscritas[0];
        if (socio.ClasesInscritas.Count > 1) PickerClase2.SelectedItem = socio.ClasesInscritas[1];
        if (socio.ClasesInscritas.Count > 2) PickerClase3.SelectedItem = socio.ClasesInscritas[2];
        if (socio.ClasesInscritas.Count > 3) PickerClase4.SelectedItem = socio.ClasesInscritas[3];
    }

    private async void OnGuardarClicked(object sender, EventArgs e)
    {
        // 🔴 1. VALIDAR CÉDULA
        if (string.IsNullOrWhiteSpace(EntryId.Text))
        {
            await DisplayAlert("Error", "La cédula es obligatoria", "OK");
            return;
        }

        if (!int.TryParse(EntryId.Text, out int cedula))
        {
            await DisplayAlert("Error", "La cédula debe ser numérica", "OK");
            return;
        }

        if (EntryId.Text.Length < 6)
        {
            await DisplayAlert("Error", "La cédula no es válida", "OK");
            return;
        }

        // 🔴 VALIDAR DUPLICADO (🔥 CLAVE)
        bool existe = DataSocio.ListaSocios
            .Any(s => s.Id == cedula && s != _socioEdicion);

        if (existe)
        {
            await DisplayAlert("Error", "Ya existe un socio con esta cédula", "OK");
            return;
        }

        // 🔴 2. VALIDACIONES BÁSICAS
        if (string.IsNullOrWhiteSpace(EntryNombre.Text) || string.IsNullOrWhiteSpace(EntryEmail.Text))
        {
            await DisplayAlert("Error", "Por favor ingresa nombre y correo", "OK");
            return;
        }

        string nivel = PickerNivel.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(nivel))
        {
            await DisplayAlert("Error", "Selecciona un nivel de membresía", "OK");
            return;
        }

        // 🔴 3. CLASES
        var clasesSeleccionadas = new List<string>();

        if (PickerClase1.SelectedItem != null) clasesSeleccionadas.Add(PickerClase1.SelectedItem.ToString());
        if (PickerClase2.IsVisible && PickerClase2.SelectedItem != null) clasesSeleccionadas.Add(PickerClase2.SelectedItem.ToString());
        if (PickerClase3.IsVisible && PickerClase3.SelectedItem != null) clasesSeleccionadas.Add(PickerClase3.SelectedItem.ToString());
        if (PickerClase4.IsVisible && PickerClase4.SelectedItem != null) clasesSeleccionadas.Add(PickerClase4.SelectedItem.ToString());

        if (clasesSeleccionadas.Count != clasesSeleccionadas.Distinct().Count())
        {
            await DisplayAlert("Clases Repetidas", "No puedes seleccionar la misma clase más de una vez.", "Reintentar");
            return;
        }

        if (clasesSeleccionadas.Count == 0)
        {
            await DisplayAlert("Error", "Debes seleccionar al menos una clase", "OK");
            return;
        }

        // 🔥 4. EDICIÓN
        if (_socioEdicion != null)
        {
            _socioEdicion.Id = cedula;
            _socioEdicion.Nombre = EntryNombre.Text;
            _socioEdicion.Email = EntryEmail.Text;
            _socioEdicion.NivelMembresia = nivel;

            foreach (var act in DataService.Actividades)
            {
                act.Inscritos.Remove(_socioEdicion);
            }

            _socioEdicion.ClasesInscritas.Clear();

            foreach (var nombreClase in clasesSeleccionadas)
            {
                var actividad = DataService.Actividades.FirstOrDefault(a => a.Nombre == nombreClase);
                if (actividad != null)
                {
                    actividad.Inscritos.Add(_socioEdicion);
                    _socioEdicion.ClasesInscritas.Add(nombreClase);
                }
            }

            await DisplayAlert("Éxito", "Socio actualizado correctamente.", "OK");
        }
        else
        {
            // 🔥 5. NUEVO SOCIO
            var nuevoSocio = new Socio
            {
                Id = cedula,
                Nombre = EntryNombre.Text,
                Email = EntryEmail.Text,
                NivelMembresia = nivel,
                FechaInscripcion = DateTime.Now,
                ClasesInscritas = new List<string>()
            };

            foreach (var nombreClase in clasesSeleccionadas)
            {
                var actividad = DataService.Actividades.FirstOrDefault(a => a.Nombre == nombreClase);
                if (actividad != null)
                {
                    actividad.Inscritos.Add(nuevoSocio);
                    nuevoSocio.ClasesInscritas.Add(nombreClase);
                }
            }

            DataSocio.ListaSocios.Add(nuevoSocio);

            await DisplayAlert("Éxito", "Socio registrado correctamente.", "OK");
        }

        await Navigation.PopAsync();
    }

    private void OnNivelChanged(object sender, EventArgs e)
    {
        string nivel = PickerNivel.SelectedItem?.ToString();

        if (PickerClase2 == null) return;

        PickerClase2.IsVisible = (nivel == "Plata" || nivel == "Oro");
        PickerClase3.IsVisible = (nivel == "Oro");
        PickerClase4.IsVisible = (nivel == "Oro");
    }

    private async void OnVolverClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}