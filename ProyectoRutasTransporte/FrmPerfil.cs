using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccesoDatos;
using Entidades;
using Manejadores;
using MySql.Data.MySqlClient;


namespace ProyectoRutasTransporte
{
    public partial class FrmPerfil : Form
    {
        ManejadorUsuarios mu;
        public FrmPerfil()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarPerfil(this);   // <- nuevo
            mu = new ManejadorUsuarios();
            CargarPerfil();


        }



        private void btnRegresar_Click(object sender, EventArgs e)
        {
            FrmMenuPrincipal m = new FrmMenuPrincipal();
            m.Show();
            this.Hide();
        }

        private void btnEditarDatos_Click(object sender, EventArgs e)
        {

            FrmEditarDatos ed = new FrmEditarDatos();
            ed.ShowDialog();
            CargarPerfil();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            EntidadRutas.UsuarioActual = null;
            Form1 m = new Form1();
            m.Show();
            this.Hide();
        }

        private void FrmPerfil_Load(object sender, EventArgs e)
        {

        }
        private void CargarPerfil()
        {
            if (string.IsNullOrEmpty(EntidadRutas.UsuarioActual))
            {
                ManejadorDiseno.MostrarMensaje("No hay una sesión iniciada.");
                return;
            }

            Conectar conexion = new Conectar("localhost", "root", "", "proyectorutas");

            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se reemplazó la concatenación '{usuario}' por el parámetro @u.
            // POR QUÉ: Mantiene la protección contra Inyección SQL consistente con el resto del proyecto.
            DataSet ds = conexion.Consultar(
                "SELECT id_usuarios, nombre, clave FROM usuarios WHERE nombre = @u",
                "usuarios",
                new MySqlParameter("@u", EntidadRutas.UsuarioActual)
            );
            // --------------------- FIN DE CAMBIO ----------------------

            if (ds.Tables["usuarios"] != null && ds.Tables["usuarios"].Rows.Count > 0)
            {
                DataRow fila = ds.Tables["usuarios"].Rows[0];

                lblUsuario.Text = fila["nombre"].ToString();

                // -------------------- INICIO DE CAMBIO --------------------
                // QUÉ SE CAMBIÓ: Se muestran puntos fijos ("••••••••") en lblClave y se pasa "" en la clave a FrmEditarDatos.
                // POR QUÉ: Como la contraseña ahora se guarda cifrada con SHA-256 (64 caracteres irreversibles),
                // mostrarla directamente desbordaría la etiqueta y expondría el hash. Así se mantiene oculta (PU-SEG-06)
                // y en FrmEditarDatos solo se actualiza la contraseña si el usuario escribe una nueva.
                lblClave.Text = "••••••••";

                // Recuperar el ID y los datos del usuario
                FrmEditarDatos.user = new EntidadUsuarios(
                    Convert.ToInt32(fila["id_usuarios"]),
                    fila["nombre"].ToString(),
                    ""
                );
                // --------------------- FIN DE CAMBIO ----------------------
            }
            else
            {
                ManejadorDiseno.MostrarMensaje("No se encontró el usuario en la base de datos.");
            }
        }

    }
}