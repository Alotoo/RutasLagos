using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccesoDatos;
using Entidades;
// -------------------- INICIO DE CAMBIO --------------------
// POR QUÉ: Se importa MySqlClient para usar MySqlParameter en Guardar, Editar y Borrar.
using MySql.Data.MySqlClient;
// --------------------- FIN DE CAMBIO ----------------------


namespace Manejadores
{
    public class ManejadorUsuarios
    {

        Conectar c = new Conectar("localhost", "root", "", "proyectorutas");

        // -------------------- INICIO DE CAMBIO --------------------
        // QUÉ SE CAMBIÓ: Se agregaron dos constructores: uno vacío (para que los formularios sigan igual)
        // y uno que recibe un objeto 'Conectar'.
        // POR QUÉ: El proyecto de pruebas unitarias (RutasLagos.Test) necesita pasarle la conexión a la BD de pruebas
        // (proyectorutas_test) sin tocar la BD real.
        public ManejadorUsuarios() { }
        public ManejadorUsuarios(Conectar bd) { c = bd; }
        // --------------------- FIN DE CAMBIO ----------------------

        public string Guardar(EntidadUsuarios user)
        {
            // -------------------- INICIO DE CAMBIO --------------------
            // POR QUÉ: Consulta parametrizada + cifrado SHA2 para proteger contra Inyección SQL y texto plano.
            return c.Comando(
                "insert into usuarios values(null, @n, SHA2(@c, 256))",
                new MySqlParameter("@n", user.Nombre),
                new MySqlParameter("@c", user.Clave)
            );
            // --------------------- FIN DE CAMBIO ----------------------
        }

        public string Editar(EntidadUsuarios user)
        {
            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ:
            // 1. Si el usuario deja la clave vacía al editar, solo actualiza el nombre y conserva su clave cifrada anterior.
            // 2. Si escribe una clave nueva, la cifra con SHA2(@c, 256) y usa parámetros (@n, @c, @id).
            // POR QUÉ: Evita sobrescribir la clave con un hash vacío cuando solo quiere cambiar su nombre de usuario,
            // y bloquea Inyección SQL en la edición (prueba PU-SEG-03).
            if (string.IsNullOrWhiteSpace(user.Clave))
            {
                return c.Comando(
                    "update usuarios set nombre = @n where id_usuarios = @id",
                    new MySqlParameter("@n", user.Nombre),
                    new MySqlParameter("@id", user.Id_usuarios)
                );
            }

            return c.Comando(
                "update usuarios set nombre = @n, clave = SHA2(@c, 256) where id_usuarios = @id",
                new MySqlParameter("@n", user.Nombre),
                new MySqlParameter("@c", user.Clave),
                new MySqlParameter("@id", user.Id_usuarios)
            );
            // --------------------- FIN DE CAMBIO ----------------------
        }

        public string Borrar(EntidadUsuarios user)
        {
            string r = "";
            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se corrigió el texto del mensaje (antes decía "actualizar" aunque ejecuta un DELETE)
            // y se parametrizó el id_usuarios.
            var rs = MessageBox.Show($"Estas seguro de eliminar los datos de usuario: {user.Nombre}", "Atención", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.Yes)
            {
                r = c.Comando("delete from usuarios where id_usuarios = @id", new MySqlParameter("@id", user.Id_usuarios));
            }
            // --------------------- FIN DE CAMBIO ----------------------
            return r;

        }


    }
}