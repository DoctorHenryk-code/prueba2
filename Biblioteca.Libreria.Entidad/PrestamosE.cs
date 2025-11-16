using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca.Libreria.Entidad
{
    public class PrestamosE
    {
        public int id_prestamo { get; set; }
        public int id_usuario { get; set; }
        public int id_libro { get; set; }
        public int devuelto { get; set; }
        public DateTime fecha_prestamo { get; set; }
        public DateTime fecha_devolucion { get; set; }

    }
}
