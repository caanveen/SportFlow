using System;
using System.Collections.Generic;
using System.Text;

namespace SportFlow.Clases
{
    internal class Usuario
    {
        public string Nombre { get; set; }
        public string Contraseña { get; set; }

        public Usuario() {
            Nombre = "Admin";
            Contraseña = "1234";
        }

        public bool validarAcceso(string usuario, string clave)
        {
            if (usuario == Nombre && clave == Contraseña)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
