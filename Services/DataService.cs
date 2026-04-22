using SportFlow.Disciplinas;
using System;
using System.Collections.Generic;

namespace SportFlow.Services
{
    public static class DataService
    {
        public static List<Actividad> Actividades { get; set; } = new List<Actividad>
{
            new Actividad
            {
                Nombre = "Yoga",
                Imagen = "yoga.png",
                ColorHex ="#7f0000"
            },
            new Actividad
            {
                Nombre = "Crossfit",
                Imagen = "crossfit.png",
                ColorHex ="#bd0003"
            },
            new Actividad
            {
                Nombre = "Natación",
                Imagen = "natacion.png",
                ColorHex ="#ff0000"
            },
            new Actividad
            {
                Nombre = "Spinning",
                Imagen = "spinning.png",
                ColorHex ="#ff6c3e"
            },
            new Actividad
            {
                Nombre = "Boxeo",
                Imagen = "boxeo.png",
                ColorHex ="#ffa372"
            }
        };
    };
}
