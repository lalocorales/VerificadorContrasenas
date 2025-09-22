using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace VerificadorContrasenas
{
    public partial class Form1 : Form
    {
        // Lista interna de usuarios
        private List<Usuario> usuarios = new List<Usuario>();
        // Clase que contiene la lógica de verificación y cifrado
        private Acciones acciones = new Acciones();

        public Form1()
        {
            InitializeComponent();

            // Configurar DataGridView si no tiene columnas definidas en el diseñador
            // Se mostrarán tres columnas: Usuario, Contraseña (texto plano) y Nivel de seguridad
            if (dataGridViewUsuarios.Columns.Count == 0)
            {
                dataGridViewUsuarios.Columns.Add("Usuario", "Usuario");
                dataGridViewUsuarios.Columns.Add("Contrasena", "Contraseña");
                dataGridViewUsuarios.Columns.Add("NivelSeguridad", "Nivel");
                dataGridViewUsuarios.ReadOnly = true;
                dataGridViewUsuarios.AllowUserToAddRows = false;
            }
        }

        // Evento del botón "Mostrar"
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // Actualiza la cuadrícula en base a la lista actual de usuarios
            dataGridViewUsuarios.DataSource = null; // Limpiar cualquier binding previo
            dataGridViewUsuarios.Rows.Clear();

            foreach (var u in usuarios)
            {
                dataGridViewUsuarios.Rows.Add(u.Nombre, u.Contrasena, u.NivelSeguridad);
            }
        }

        // Evento del botón "Agregar"
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string usuarioNombre = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuarioNombre) || string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Debes ingresar usuario y contraseña.");
                return;
            }

            // Verificar la contraseña para determinar su nivel de seguridad
            string nivel = acciones.VerificarContrasena(contrasena);
            // Cifrar la contraseña (SHA256 + Base64)
            string contrasenaCifrada = acciones.CifrarContrasena(contrasena);

            // Crear un nuevo objeto de tipo Usuario y agregarlo a la lista
            Usuario nuevo = new Usuario
            {
                Nombre = usuarioNombre,
                Contrasena = contrasena,
                NivelSeguridad = nivel,
                ContrasenaCifrada = contrasenaCifrada
            };
            usuarios.Add(nuevo);

            // Mostrar la contraseña cifrada en el control correspondiente
            txtContrasenaCifrada.Text = contrasenaCifrada;

            // Añadir la entrada a la cuadrícula directamente (puedes omitir si prefieres usar btnMostrar)
            dataGridViewUsuarios.Rows.Add(nuevo.Nombre, nuevo.Contrasena, nuevo.NivelSeguridad);

            // Limpiar campos de entrada
            txtUsuario.Clear();
            txtContrasena.Clear();
        }
    }
}
