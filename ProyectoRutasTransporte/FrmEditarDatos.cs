using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidades;
using Manejadores;


namespace ProyectoRutasTransporte
{
    public partial class FrmEditarDatos : Form
    {
        ManejadorUsuarios Mu;
        public static EntidadUsuarios user = new EntidadUsuarios(0, "", "");

        public FrmEditarDatos()
        {
            InitializeComponent();
            ManejadorDiseno.AplicarEditarDatos(this);
            Mu = new ManejadorUsuarios();
            if (FrmEditarDatos.user.Id_usuarios > 0)
            {
                txtUsuario.Text = FrmEditarDatos.user.Nombre;
                // -------------------- INICIO DE CAMBIO --------------------
                // QUÉ SE CAMBIÓ: Se deja txtClave vacío en lugar de cargar FrmEditarDatos.user.Clave.
                // POR QUÉ: Como la clave ahora está cifrada con SHA-256 (64 caracteres), si la cargáramos aquí
                // el usuario vería el hash y al guardar se volvería a cifrar encima. Dejándolo vacío,
                // si no escribe nada conserva su clave actual; si escribe una nueva, se actualiza cifrada.
                txtClave.Text = "";
                // --------------------- FIN DE CAMBIO ----------------------
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {

            // Validar que el usuario no esté vacío
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                ManejadorDiseno.MostrarMensaje("El usuario no puede estar vacío");
                txtUsuario.Focus();
                return;
            }

            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ:
            // 1. La contraseña solo es obligatoria si es un usuario nuevo (Id_usuarios == 0), porque al editar
            //    puede dejarse vacía para conservar la contraseña actual.
            // 2. Se captura el string 'error' que devuelve Mu.Editar / Mu.Guardar para avisar al usuario si
            //    intentó ponerse un nombre que ya pertenece a otra cuenta (restricción UNIQUE, prueba PU-LOG-08).
            if (FrmEditarDatos.user.Id_usuarios == 0 && string.IsNullOrWhiteSpace(txtClave.Text))
            {
                ManejadorDiseno.MostrarMensaje("La contraseña no puede estar vacía");
                txtClave.Focus();
                return;
            }

            try
            {
                string error = "";
                if (FrmEditarDatos.user.Id_usuarios > 0)
                {
                    error = Mu.Editar(new EntidadUsuarios(
                        FrmEditarDatos.user.Id_usuarios,
                        txtUsuario.Text.Trim(),
                        txtClave.Text));
                }
                else
                {
                    error = Mu.Guardar(new EntidadUsuarios(0,
                        txtUsuario.Text.Trim(),
                        txtClave.Text));
                }

                if (error != "")
                {
                    if (error.Contains("Duplicate"))
                        ManejadorDiseno.MostrarMensaje("Este nombre de usuario ya se encuentra registrado");
                    else
                        ManejadorDiseno.MostrarMensaje("No se pudieron guardar los datos: " + error);
                    return;
                }
            }
            catch (Exception ex)
            {
                ManejadorDiseno.MostrarMensaje("No se pudieron guardar los datos: " + ex.Message);
                return;
            }
            // --------------------- FIN DE CAMBIO ----------------------

            EntidadRutas.UsuarioActual = txtUsuario.Text.Trim();
            Close();
        }



        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se quitaron 'FrmPerfil m = new FrmPerfil(); m.Show();'.
            // POR QUÉ: FrmPerfil ya está abierto detrás (porque llamó a esta ventana con ShowDialog).
            // Crear uno nuevo provocaba que quedaran dos ventanas de Perfil abiertas al mismo tiempo.
            this.Close();
            // --------------------- FIN DE CAMBIO ----------------------
        }
    }
}