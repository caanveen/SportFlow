using SportFlow.Clases;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq; // Añadimos Linq para facilitar la búsqueda

namespace SportFlow.Services
{
    public static class DataSocio
    {
        // Creamos el socio de prueba como una variable estática para poder manipularlo fácilmente
        private static Socio socioInicial = new Socio
        {
            Id = 1067938125,
            Nombre = "Carlos Vergara",
            Email = "carlos@mail.com",
            NivelMembresia = "Oro",
            FechaInscripcion = DateTime.Now,
            // 1. Le asignamos los nombres de las clases en su perfil
            ClasesInscritas = new List<string> { "Yoga", "Crossfit", "Natación", "Spinning" }
        };

        public static ObservableCollection<Socio> ListaSocios { get; set; } = new ObservableCollection<Socio>
        {
            socioInicial
        };

        // 2. Método para vincular los datos iniciales con el DataService de Clases
        // Llama a este método en el App.xaml.cs o en el constructor de tu primera página
        public static void InicializarVinculos()
        {
            foreach (var nombreClase in socioInicial.ClasesInscritas)
            {
                var actividad = DataService.Actividades.FirstOrDefault(a => a.Nombre == nombreClase);
                if (actividad != null)
                {
                    // Esto hace que el contador (Inscritos.Count) suba de 0 a 1 en la pestaña de Clases
                    if (!actividad.Inscritos.Contains(socioInicial))
                    {
                        actividad.Inscritos.Add(socioInicial);
                    }
                }
            }
        }
    }
}