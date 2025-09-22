using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VerificadorContrasenas
{
    internal class Usuario
    {
        public string ?Nombre { get; set; }
        public string? Contrasena { get; set; }
        public string? NivelSeguridad { get; set; }
        public string? ContrasenaCifrada { get; set; }
    }
}
