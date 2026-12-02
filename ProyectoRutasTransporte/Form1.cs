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
using Entidades;
using Manejadores;

namespace ProyectoRutasTransporte
{
    public partial class Form1 : Form
    {

        ManejadorLogin ml;
        Conectar conexion;
        public Form1()
        {
            InitializeComponent();
            conexion = new Conectar("localhost", "root", "", "proyectorutas");
            ml = new ManejadorLogin(conexion);

            ManejadorDiseno.AplicarLogin(this, button1_Click, btnRegistro_Click);

        }


        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            ml.VerClave(txtContra, '*');
        }

        private void button1_Click(object sender, EventArgs e)
        {

            var rs = ml.Validar(txtUsuario, txtContra);

            if (rs.Equals("C0rr3cto"))
            {
                EntidadRutas.UsuarioActual = txtUsuario.Text.Trim();

                // Registrar el inicio de sesión
                string usuario = txtUsuario.Text.Trim().Replace("'", "''");
                string insertar = @"INSERT INTO inicios_de_sesion (fecha_hora, fk_usuario)
                    SELECT NOW(), id_usuarios
                    FROM usuarios
                    WHERE nombre = '" + usuario + "'";
                string error = conexion.Comando(insertar);

                if (error != "")
                {
                    ManejadorDiseno.MostrarMensaje("No se pudo registrar el inicio de sesión: " + error);
                }

                FrmMenuPrincipal m = new FrmMenuPrincipal();
                m.Show();
                this.Hide();
            }   // aquí termina el caso de credenciales correctas
            else
            {
                ManejadorDiseno.MostrarMensaje("Error en las credenciales, revise sus datos");
            }
        }
        

        private void pictureBox2_MouseHover(object sender, EventArgs e)
        {
            ml.VerClave(txtContra, (char)00);
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            FrmRegistro m = new FrmRegistro();
            m.Show();
            this.Hide();
        }
    }

   
}
