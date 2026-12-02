using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class EntidadUsuarios
    {
        public EntidadUsuarios(int id_usuarios, string nombre, string clave)
        {
            Id_usuarios = id_usuarios;
            Nombre = nombre;
            Clave = clave;
        }
        public int Id_usuarios { get; set; }
        public string Nombre { get; set; }
        public string Clave { get; set; }
       
    }
}
