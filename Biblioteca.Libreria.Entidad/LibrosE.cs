using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Libreria.Entidad
{
    public class LibrosE
    {
        public int id_libro { get; set; }
        public string titutlo { get; set; }
        public int id_autor { get; set; }
        public int stock { get; set; }
        public int id_categoria { get; set; }
        public string isbn { get; set; }
        public int publicacion { get; set; }
        public string editorial { get; set; }
        public string descripcion { get; set; }
        public string portada { get; set; }

    }
}
