using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccesoDatos;
using Manejadores;
// -------------------- INICIO DE CAMBIO --------------------
// POR QUÉ: Se importa MySqlClient para usar MySqlParameter en las consultas de registro.
using MySql.Data.MySqlClient;
// --------------------- FIN DE CAMBIO ----------------------

namespace ProyectoRutasTransporte
{
    public partial class FrmRegistro : Form
    {

        Conectar c = new Conectar("localhost", "root", "", "proyectorutas");
        public FrmRegistro()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarRegistro(this, btnRegistrarme_Click, btnCancelar_Click);


            this.FormClosed += (s, e) => Application.OpenForms["Form1"]?.Show();
        }

        private void btnRegistrarme_Click(object sender, EventArgs e)
        {
            // Validar que el usuario no esté vacío
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                ManejadorDiseno.MostrarMensaje("El usuario no puede estar vacío");
                txtUsuario.Focus();
                return;
            }

            // Validar que la contraseña no esté vacía
            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                ManejadorDiseno.MostrarMensaje("La contraseña no puede estar vacía");
                txtClave.Focus();
                return;
            }

            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se quitaron los .Replace() manuales y se pasaron ambas consultas a parámetros (@u, @p)
            // usando SHA2(@p, 256) al insertar la contraseña.
            // POR QUÉ: Los parámetros protegen mejor contra Inyección SQL y caracteres especiales (prueba PU-SEG-02),
            // y SHA2 guarda la contraseña cifrada para que coincida con el Login (prueba PU-SEG-04).
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            string prueba = c.ConsultarDato(
                "SELECT nombre FROM usuarios WHERE nombre = @u;",
                new MySqlParameter("@u", usuario)
            );
            if (prueba != "")
            {
                ManejadorDiseno.MostrarMensaje("Este nombre de usuario ya se encuentra registrado");
                txtUsuario.Focus();
                return;
            }

            string error = c.Comando(
                "INSERT INTO usuarios (nombre, clave) VALUES (@u, SHA2(@p, 256));",
                new MySqlParameter("@u", usuario),
                new MySqlParameter("@p", clave)
            );
            // --------------------- FIN DE CAMBIO ----------------------

            if (error != "")
            {
                ManejadorDiseno.MostrarMensaje("No se pudo completar el registro: " + error);
                return;
            }

            ManejadorDiseno.MostrarMensaje("Te has registrado correctamente", "LISTO", TipoMensaje.Exito);
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {

        }
    }
}