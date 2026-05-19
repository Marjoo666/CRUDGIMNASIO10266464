using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guia5Marjory_10266464
{
    internal class conexion
    {
        
            // Parámetros para la cadena de conexion
            public string servidor, usuario, clave, db;
            public string cadena;

            // función que tendrá la cadena de conexión
            public void conec()
            {
                servidor = "Lima\\SQLEXPRESS";
                db = "DB_Avanzada";
                usuario = "sa";
                clave = "123456";
                cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
            }
        }
    }

