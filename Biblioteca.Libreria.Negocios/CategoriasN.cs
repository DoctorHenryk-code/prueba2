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
    public class CategoriasN
    {
        CategoriasE objetoE = new CategoriasE();
        CategoriasD objetoD = new CategoriasD();

        public DataSet Listar_Categorias()
        {
            return objetoD.Listar_Categorias();
        }
        public DataSet Buscar_Categorias(CategoriasE categoria)
        {
            return objetoD.Buscar_Categorias(categoria);
        }
        public void Insertar_Categorias(CategoriasE categoria)
        {
            objetoD.Insertar_Categorias(categoria);
        }
        public void Actualizar_Categorias(CategoriasE categoria)
        {
            objetoD.Actualizar_Categorias(categoria);
        }
        public void Eliminar_Categoria(CategoriasE categoria)
        {
            objetoD.Eliminar_Categorias(categoria);
        }
    }
}
