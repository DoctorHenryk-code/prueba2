using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using Biblioteca.Libreria.Entidad;
using Microsoft.ApplicationBlocks.Data;

namespace Biblioteca.Libreria.Datos
{
    public class LibrosD:Utiles
    {
        LibrosE objetoE = new LibrosE();
        public DataSet Listar_Libros()
        {
            return SqlHelper.ExecuteDataset(conexion, "listar_libros");
        }
        public DataSet Buscar_Libros(LibrosE libro)
        {
            return SqlHelper.ExecuteDataset(conexion, "buscar_libros", libro.id_libro);
        }
        public void Insertar_Libros(LibrosE libro)
        {
            SqlHelper.ExecuteNonQuery(conexion, "insertar_libros", libro.titutlo, libro.id_autor, libro.stock, libro.id_categoria, libro.isbn, libro.publicacion, libro.editorial, libro.descripcion, libro.portada);
        }
        public void Actualizar_Libros(LibrosE libro)
        {
            SqlHelper.ExecuteNonQuery(conexion, "actualizar_libros", libro.id_libro, libro.titutlo, libro.id_autor, libro.stock, libro.id_categoria, libro.isbn, libro.publicacion, libro.editorial, libro.descripcion, libro.portada);
        }
        public void Eliminar_Libros(LibrosE libro)
        {
            SqlHelper.ExecuteNonQuery(conexion, "eliminar_libros", libro.id_libro);
        }
    }
}
