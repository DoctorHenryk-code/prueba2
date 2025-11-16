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
    public class UsuariosD:Utiles
    {
        UsuariosE objetoE = new UsuariosE();
        public DataSet Listar_Usuarios()
        {
            return SqlHelper.ExecuteDataset(conexion, "listar_usuarios");
        }
        public DataSet Buscar_Usuarios(UsuariosE usuario)
        {
            return SqlHelper.ExecuteDataset(conexion, "buscar_usuarios", usuario.id_usuario);
        }
        public void Insertar_Usuarios(UsuariosE usuario)
        {
            SqlHelper.ExecuteNonQuery(conexion, "insertar_usuarios", usuario.nombre, usuario.dni, usuario.usuario, usuario.clave, usuario.id_rol, usuario.telefono);
        }
        public void Actualizar_Usuarios(UsuariosE usuario)
        {
            SqlHelper.ExecuteNonQuery(conexion, "actualizar_usuarios", usuario.id_usuario, usuario.nombre, usuario.dni, usuario.usuario, usuario.clave, usuario.id_rol, usuario.telefono);
        }
        public void Eliminar_Usuarios(UsuariosE usuario)
        {
            SqlHelper.ExecuteNonQuery(conexion, "eliminar_usuarios", usuario.id_usuario);
        }

    }
}
