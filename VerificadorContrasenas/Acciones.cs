using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace VerificadorContrasenas
{
    internal class Acciones
    {
        /// <summary>
        /// Verifica la fuerza de la contraseña.
        /// Devuelve "Débil", "Media" o "Fuerte".
        /// </summary>
        public string VerificarContrasena(string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 8)
                return "Débil";

            bool tieneMayus = Regex.IsMatch(contrasena, "[A-Z]");
            bool tieneMinus = Regex.IsMatch(contrasena, "[a-z]");
            bool tieneNumero = Regex.IsMatch(contrasena, "[0-9]");
            bool tieneSimbolo = Regex.IsMatch(contrasena, "[^a-zA-Z0-9]");

            int puntos = 0;
            if (tieneMayus) puntos++;
            if (tieneMinus) puntos++;
            if (tieneNumero) puntos++;
            if (tieneSimbolo) puntos++;

            if (puntos <= 2)
                return "Débil";
            else if (puntos == 3)
                return "Media";
            else
                return "Fuerte";
        }

        /// <summary>
        /// Cifra la contraseña usando SHA256 y la codifica en Base64.
        /// </summary>
        public string CifrarContrasena(string contrasena)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contrasena);
                byte[] hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}
