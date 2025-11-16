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
    public class CategoriasD:Utiles
    {
        CategoriasE objetoE = new CategoriasE();
        public DataSet Listar_Categorias()
        {
            return SqlHelper.ExecuteDataset(conexion, "listar_categorias");
        }
        public DataSet Buscar_Categorias(CategoriasE categoria)
        {
            return SqlHelper.ExecuteDataset(conexion, "buscar_categorias", categoria.id_categoria);
        }
        public void Insertar_Categorias(CategoriasE categoria)
        {
            SqlHelper.ExecuteNonQuery(conexion, "insertar_categorias", categoria.categoria);
        }
        public void Actualizar_Categorias(CategoriasE categoria)
        {
            SqlHelper.ExecuteNonQuery(conexion, "actualizar_categorias", categoria.id_categoria, categoria.categoria);
        }
        public void Eliminar_Categorias(CategoriasE categoria)
        {
            SqlHelper.ExecuteNonQuery(conexion, "eliminar_categorias", categoria.id_categoria);
        }
    }
}
