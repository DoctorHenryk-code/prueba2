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
    public class PrestamosD:Utiles
    {
        PrestamosE objetoE = new PrestamosE();
        public DataSet Listar_Prestamos()
        {
            return SqlHelper.ExecuteDataset(conexion, "listar_prestamos");
        }
        public DataSet Buscar_Prestamos(PrestamosE prestamo)
        {
            return SqlHelper.ExecuteDataset(conexion, "buscar_prestamos", prestamo.id_prestamo);
        }
        public void Insertar_Prestamos(PrestamosE prestamo)
        {
            SqlHelper.ExecuteNonQuery(conexion, "insertar_prestamos", prestamo.id_usuario, prestamo.id_libro, prestamo.devuelto, prestamo.fecha_prestamo, prestamo.fecha_devolucion);
        }
        public void Actualizar_Prestamos(PrestamosE prestamo)
        {
            SqlHelper.ExecuteNonQuery(conexion, "actualizar_prestamos", prestamo.id_prestamo, prestamo.id_usuario, prestamo.id_libro, prestamo.devuelto, prestamo.fecha_prestamo, prestamo.fecha_devolucion);
        }
        public void Eliminar_Prestamo(PrestamosE prestamo)
        {
            SqlHelper.ExecuteNonQuery(conexion, "eliminar_prestamos", prestamo.id_prestamo);
        }
    }
}
