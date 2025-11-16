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
    public class UsuariosN
    {
        UsuariosE objetoE = new UsuariosE();
        UsuariosD objetoD = new UsuariosD();

        public DataSet Listar_Usuarios()
        {
            return objetoD.Listar_Usuarios();
        }
        public DataSet Buscar_Usuarios(UsuariosE usuario)
        {
            return objetoD.Buscar_Usuarios(usuario);
        }
        public void Insertar_Usuarios(UsuariosE usuario)
        {
            objetoD.Insertar_Usuarios(usuario);
        }
        public void Actualizar_Usuarios(UsuariosE usuario)
        {
            objetoD.Actualizar_Usuarios(usuario);
        }
        public void Eliminar_Usuarios(UsuariosE usuario)
        {
            objetoD.Eliminar_Usuarios(usuario);
        }
    }
}
