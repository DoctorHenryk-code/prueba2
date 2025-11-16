using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Libreria.Entidad
{
    public class AutoresE
    {
        public int id_autor { get; set; }
        public string nombre { get; set; }
        public string nacionalidad { get; set; }
        public string biografia { get; set; }
        public DateTime fecha_nacimiento { get; set; }
        public DateTime fecha_fallecimiento { get; set; }
        public string genero_literario { get; set; }
        public string idioma { get; set; }
        public string foto { get; set; }

    }
}
