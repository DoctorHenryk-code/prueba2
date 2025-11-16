using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca.Libreria.Entidad;
using Biblioteca.Libreria.Datos;
using System.Data;

namespace Biblioteca.Libreria.Negocios
{
    public class LibrosN
    {
        LibrosE objetoE = new LibrosE();
        LibrosD objetoD = new LibrosD();

        public DataSet Listar_Libros()
        {
            return objetoD.Listar_Libros();
        }
        public DataSet Buscar_Libros(LibrosE libro)
        {
            return objetoD.Buscar_Libros(libro);
        }
        public void Insertar_Libros(LibrosE libro)
        {
            objetoD.Insertar_Libros(libro);
        }
        public void Actualizar_Libros(LibrosE libro)
        {
            objetoD.Actualizar_Libros(libro);
        }
        public void Eliminar_Libros(LibrosE libro)
        {
            objetoD.Eliminar_Libros(libro);
        }

    }
}
