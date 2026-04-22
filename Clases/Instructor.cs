using System;
using System.Collections.Generic;
using System.Text;

namespace SportFlow.Clases
{
    public class Instructor : Persona
    {
        public string Especialidad { get; set; }

        public List<string> ClasesAsignadas { get; set; } = new();
    }
}
