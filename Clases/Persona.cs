using System;
using System.Collections.Generic;
using System.Text;

namespace SportFlow.Clases
{
    public abstract class Persona
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }

    }
}
