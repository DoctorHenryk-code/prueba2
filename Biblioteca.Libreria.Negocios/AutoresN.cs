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
    public class AutoresN
    {
        AutoresE objetoE = new AutoresE();
        AutoresD objetoD = new AutoresD();

        public DataSet Listar_Autores()
        {
            return objetoD.Listar_Autores();
        }
        public DataSet Buscar_Autores(AutoresE autor)
        {
            return objetoD.Buscar_Autores(autor);
        }
        public void Insertar_Autores(AutoresE autor)
        {
            objetoD.Insertar_Autores(autor);
        }
        public void Actualizar_Autores(AutoresE autor)
        {
            objetoD.Actualizar_Autores(autor);
        }
        public void Eliminar_Autores(AutoresE autor)
        {
            objetoD.Eliminar_Autores(autor);
        }
    }
}
