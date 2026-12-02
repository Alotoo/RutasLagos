using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace AccesoDatos
{
    public class Conectar
    {

        //agregar MySql.Data.dll  o instalar paquetes nuget
        MySqlConnection conn;
        public Conectar(string servidor, string usuario, string clave, string bd)
        {
            conn = new MySqlConnection($"server={servidor}; user={usuario}; password={clave}; database={bd}; port=3306;");  //Yo tengo que especificar el puerto
        }

        public object MessageBox { get; private set; }

        // -------------------- INICIO DE CAMBIO --------------------
        // QUÉ SE CAMBIÓ: Se agregó el parámetro opcional 'params MySqlParameter[] parametros'.
        // POR QUÉ: Permite enviar los valores del usuario separados de la consulta SQL (consultas parametrizadas)
        // para bloquear ataques de Inyección SQL (pruebas PU-SEG-01 a PU-SEG-03). Al ser 'params' (opcional),
        // todos los demás formularios que llaman a Comando(sql) sin parámetros siguen funcionando sin modificar nada.
        // Además, se valida 'conn.State == ConnectionState.Open' antes de cerrar para evitar errores si MySQL está apagado.
        public string Comando(string codigo, params MySqlParameter[] parametros)  //metodo para insertar comandos 
        {
            var rs = "";
            try
            {
                MySqlCommand cmd = new MySqlCommand(codigo, conn);
                if (parametros != null && parametros.Length > 0)
                {
                    cmd.Parameters.AddRange(parametros);
                }
                conn.Open(); //abrir
                cmd.ExecuteNonQuery();
                conn.Close(); //cerrar
            }
            catch (Exception ex)
            {
                rs = ex.Message;
                if (conn.State == ConnectionState.Open) conn.Close();
            }
            return rs;
        }

        // QUÉ SE CAMBIÓ: Igual que en Comando, se agregó 'params MySqlParameter[] parametros' usando MySqlCommand.
        // POR QUÉ: Evita Inyección SQL en las consultas SELECT (como el Login) sin romper las llamadas existentes.
        public DataSet Consultar(string consulta, string tabla, params MySqlParameter[] parametros)  //metodo para mostrar TODA la tabla 
        {
            DataSet ds = new DataSet();
            try
            {
                MySqlCommand cmd = new MySqlCommand(consulta, conn);
                if (parametros != null && parametros.Length > 0)
                {
                    cmd.Parameters.AddRange(parametros);
                }
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                conn.Open();
                da.Fill(ds, tabla);
                conn.Close();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
            return ds;
        }

        // QUÉ SE CAMBIÓ:
        // 1. Se agregó soporte para parámetros (anti Inyección SQL).
        // 2. Se eliminó 'cmd.ExecuteNonQuery();' que estaba justo después de 'ExecuteScalar()' porque ejecutaba la consulta dos veces.
        // 3. En el catch se cambió 'return "no";' por 'return "";' porque si Laragon estaba apagado, FrmRegistro recibía "no"
        //    y creía falsamente que el nombre de usuario ya existía en la base de datos.
        public string ConsultarDato(string consulta, params MySqlParameter[] parametros)
        {
            try
            {
                conn.Open();

                MySqlCommand cmd = new MySqlCommand(consulta, conn);
                if (parametros != null && parametros.Length > 0)
                {
                    cmd.Parameters.AddRange(parametros);
                }

                object resultado = cmd.ExecuteScalar();

                conn.Close();

                return resultado == null ? "" : resultado.ToString();
            }
            catch (Exception ex)
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                return "";
            }
        }
        // --------------------- FIN DE CAMBIO ----------------------
    }
}