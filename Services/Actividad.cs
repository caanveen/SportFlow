using SportFlow.Clases;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class Actividad : INotifyPropertyChanged
{
    public string Nombre { get; set; }
    public string Imagen { get; set; }
    public string ColorHex { get; set; }

    // 🔥 NUEVO: INSTRUCTOR ASIGNADO
    private Instructor _instructorAsignado;
    public Instructor InstructorAsignado
    {
        get => _instructorAsignado;
        set
        {
            _instructorAsignado = value;
            OnPropertyChanged(); // 🔥 ACTUALIZA LA UI
        }
    }

    // 🔥 SOCIOS
    public ObservableCollection<Socio> Inscritos { get; set; } = new();

    // 🔥 CONTADOR PARA UI
    public int CantidadInscritos => Inscritos.Count;

    public event PropertyChangedEventHandler PropertyChanged;

    public Actividad()
    {
        // 🔥 ACTUALIZA CUANDO CAMBIAN LOS SOCIOS
        Inscritos.CollectionChanged += (s, e) =>
        {
            OnPropertyChanged(nameof(CantidadInscritos));
        };
    }

    protected void OnPropertyChanged([CallerMemberName] string nombre = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
    }
}