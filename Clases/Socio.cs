
using System;

namespace SportFlow.Clases
{
    public class Socio : Persona
    {
        public string NivelMembresia { get; set; }
        public DateTime FechaInscripcion { get; set; }

        public List<string> ClasesInscritas { get; set; } = new List<string>();

        public Socio()
        {
            FechaInscripcion = DateTime.Now;
        }
    }
}