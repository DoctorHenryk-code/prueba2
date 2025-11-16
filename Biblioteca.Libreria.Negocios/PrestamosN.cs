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
    public class PrestamosN
    {
        PrestamosE objetoE = new PrestamosE();
        PrestamosD objetoD = new PrestamosD();

        public DataSet Listar_Prestamos()
        {
            return objetoD.Listar_Prestamos();
        }
        public DataSet Buscar_Prestamos(PrestamosE prestamo)
        {
            return objetoD.Buscar_Prestamos(prestamo);
        }
        public void Insertar_Prestamos(PrestamosE prestamo)
        {
            objetoD.Insertar_Prestamos(prestamo);
        }
        public void Actualizar_Prestamos(PrestamosE prestamo)
        {
            objetoD.Actualizar_Prestamos(prestamo);
        }
        public void Eliminar_Prestamo(PrestamosE prestamo)
        {
            objetoD.Eliminar_Prestamo(prestamo);
        }

    }
}
