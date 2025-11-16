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
    public class RolesN
    {
        RolesE objetoE = new RolesE();
        RolesD objetoD = new RolesD();

        public DataSet Listar_Roles()
        {
            return objetoD.Listar_Roles();
        }

    }
}
