using SportFlow.Clases;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SportFlow.Services
{
    public class DataInstructor
    {
        public static ObservableCollection<Instructor> ListaInstructores { get; set; } = new();

        // El constructor estático asegura que Efrain exista siempre
        static DataInstructor()
        {
            var efrain = new Instructor
            {
                Id = 1067123456,
                Nombre = "Efrain Pérez",
                Email = "efrain.perez@sportflow.com",
                Telefono = "3001234567",
                Especialidad = "Crossfit y Funcional",
                ClasesAsignadas = new List<string> { "Crossfit" }
            };

            ListaInstructores.Add(efrain);

            // Vinculación: Buscamos la clase "Crossfit" en tu DataService y le asignamos a Efrain
            var actividad = DataService.Actividades
                .FirstOrDefault(a => a.Nombre == "Crossfit");

            if (actividad != null)
            {
                actividad.InstructorAsignado = efrain;
            }
        }
    }
}