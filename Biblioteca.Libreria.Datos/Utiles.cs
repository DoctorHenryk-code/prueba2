using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Biblioteca.Libreria.Datos
{
    public class Utiles
    {
        public static string conexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }
}
