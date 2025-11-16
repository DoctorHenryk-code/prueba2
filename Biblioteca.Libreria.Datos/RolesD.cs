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
    public class RolesD:Utiles
    {
        RolesE objetoE = new RolesE();
        public DataSet Listar_Roles()
        {
            return SqlHelper.ExecuteDataset(conexion, "listar_roles");
        }

    }
}
