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
    public class AutoresD:Utiles
    {
        AutoresE objetoE = new AutoresE();
        public DataSet Listar_Autores()
        {
            return SqlHelper.ExecuteDataset(conexion, "listar_autores");
        }
        public DataSet Buscar_Autores(AutoresE autor)
        {
            return SqlHelper.ExecuteDataset(conexion, "buscar_autores", autor.id_autor);
        }
        public void Insertar_Autores(AutoresE autor)
        {
            SqlHelper.ExecuteDataset(conexion, "insertar_autores", autor.nombre, autor.nacionalidad, autor.biografia, autor.fecha_nacimiento, autor.fecha_fallecimiento, autor.genero_literario, autor.idioma, autor.foto);
        }
        public void Actualizar_Autores(AutoresE autor)
        {
            SqlHelper.ExecuteNonQuery(conexion, "actualizar_autores", autor.id_autor ,autor.nombre, autor.nacionalidad, autor.biografia, autor.fecha_nacimiento, autor.fecha_fallecimiento, autor.genero_literario, autor.idioma, autor.foto);
        }
        public void Eliminar_Autores(AutoresE autor)
        {
            SqlHelper.ExecuteNonQuery(conexion, "eliminar_autores", autor.id_autor);
        }


    }
}
