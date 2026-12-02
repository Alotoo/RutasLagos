using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AccesoDatos;
// -------------------- INICIO DE CAMBIO --------------------
// POR QUÉ: Se importa MySqlClient para poder crear los objetos MySqlParameter.
using MySql.Data.MySqlClient;
// --------------------- FIN DE CAMBIO ----------------------

namespace Manejadores
{
    public class ManejadorLogin
    {
        private readonly Conectar bd;



        public ManejadorLogin(Conectar bd)
        {
            this.bd = bd;
        }

        public string Validar(TextBox usuario, TextBox clave)
        {
            string user = usuario.Text;
            string password = clave.Text;

            if (user == "" || password == "") return "Error";

            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se reemplazó la concatenación '{user}' y '{password}' por parámetros (@u, @p)
            // y se aplicó SHA2(@p, 256) directamente en MySQL.
            // POR QUÉ:
            // 1. Los parámetros bloquean Inyección SQL (prueba PU-SEG-01: evita entrar con ' OR '1'='1' --).
            // 2. SHA2(@p, 256) cifra la contraseña escrita para compararla contra el hash guardado en la BD (prueba PU-SEG-04).
            DataSet ds = bd.Consultar(
                "SELECT * FROM usuarios WHERE nombre = @u AND clave = SHA2(@p, 256)",
                "usuarios",
                new MySqlParameter("@u", user),
                new MySqlParameter("@p", password)
            );
            // --------------------- FIN DE CAMBIO ----------------------


            if (!ds.Tables.Contains("usuarios")) return "ErrorBD";

            return ds.Tables["usuarios"].Rows.Count > 0 ? "C0rr3cto" : "Error";

        }
        public string Registrar(TextBox usuario, TextBox clave)
        {
            string user = usuario.Text.Trim();
            string pass = clave.Text;

            if (user == "" || pass == "") return "Faltan datos";

            // -------------------- INICIO DE CAMBIO --------------------
            // QUÉ SE CAMBIÓ: Se usan parámetros (@u, @p) y SHA2(@p, 256) en el INSERT.
            // POR QUÉ: Evita Inyección SQL al registrar (prueba PU-SEG-02) y guarda la contraseña cifrada
            // con SHA-256 en lugar de texto plano (prueba PU-SEG-04).
            string error = bd.Comando(
                "INSERT INTO usuarios (nombre, clave) VALUES (@u, SHA2(@p, 256))",
                new MySqlParameter("@u", user),
                new MySqlParameter("@p", pass)
            );
            // --------------------- FIN DE CAMBIO ----------------------

            if (error == "") return "Registrado";
            if (error.Contains("Duplicate")) return "Usuario existente";
            return error;
        }

        public void VerClave(TextBox clave, char valor)
        {
            clave.PasswordChar = valor;
        }
    }
}