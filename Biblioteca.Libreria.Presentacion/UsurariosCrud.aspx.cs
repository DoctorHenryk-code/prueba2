using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Biblioteca.Libreria.Negocios;
using Biblioteca.Libreria.Entidad;

namespace Biblioteca.Libreria.Presentacion
{
    public partial class UsurariosCrud : System.Web.UI.Page
    {
        UsuariosE objetoE = new UsuariosE();
        UsuariosN objetoN = new UsuariosN();
        RolesN rN = new RolesN();
        public void mostrar()
        {
            GridView1.DataSource = objetoN.Listar_Usuarios();
            GridView1.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack) { return; }
            mostrar();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Insertar")
            {
                TextBox txtNombre = (TextBox)GridView1.FooterRow.FindControl("txtNombre");
                TextBox txtDni = (TextBox)GridView1.FooterRow.FindControl("txtDni");
                TextBox txtUsuario = (TextBox)GridView1.FooterRow.FindControl("txtUsuario");
                TextBox txtClave = (TextBox)GridView1.FooterRow.FindControl("txtClave");
                DropDownList ddlRol = (DropDownList)GridView1.FooterRow.FindControl("ddlRol");
                TextBox txtTelefono = (TextBox)GridView1.FooterRow.FindControl("txtTelefono");

                objetoE.nombre = txtNombre.Text;
                objetoE.dni = txtDni.Text;
                objetoE.usuario = txtUsuario.Text;
                objetoE.clave = txtClave.Text;
                objetoE.id_rol = int.Parse(ddlRol.SelectedValue);
                objetoE.telefono = txtTelefono.Text;

                objetoN.Insertar_Usuarios(objetoE);
                GridView1.EditIndex = -1;
                mostrar();
            }
            else if (e.CommandName == "Buscar")
            {
                TextBox txtId = (TextBox)GridView1.FooterRow.FindControl("txtId");
                if (txtId.Text == "")
                {
                    mostrar();
                }
                else
                {
                    objetoE.id_usuario = int.Parse(txtId.Text);
                    GridView1.DataSource = objetoN.Buscar_Usuarios(objetoE);
                    GridView1.DataBind();
                }
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            mostrar();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int k = e.RowIndex;
            string id = GridView1.DataKeys[k].Value.ToString();
            objetoE.id_usuario = int.Parse(id);
            objetoN.Eliminar_Usuarios(objetoE);
            mostrar();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            mostrar();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int k = e.RowIndex;
            int id = Convert.ToInt32(GridView1.DataKeys[k].Value);
            TextBox txtNombre = (TextBox)GridView1.Rows[k].FindControl("txtEditNombre");
            TextBox txtDni = (TextBox)GridView1.Rows[k].FindControl("txtEditDni");
            TextBox txtUsuario = (TextBox)GridView1.Rows[k].FindControl("txtEditUsuario");
            TextBox txtClave = (TextBox)GridView1.Rows[k].FindControl("txtEditClave");
            DropDownList ddlRol = (DropDownList)GridView1.Rows[k].FindControl("ddlEditRol");
            TextBox txtTelefono = (TextBox)GridView1.Rows[k].FindControl("txtEditTelefono");
            
            objetoE.id_usuario = id;
            objetoE.nombre = txtNombre.Text;
            objetoE.dni = txtDni.Text;
            objetoE.usuario = txtUsuario.Text;
            objetoE.clave = txtClave.Text;
            objetoE.id_rol = int.Parse(ddlRol.SelectedValue);
            objetoE.telefono = txtTelefono.Text;

            objetoN.Actualizar_Usuarios(objetoE);
            GridView1.EditIndex = -1;
            mostrar();
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            mostrar();
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                DropDownList ddlRol = (DropDownList)e.Row.FindControl("ddlRol");

                if (ddlRol != null)
                {
                    ddlRol.DataSource = rN.Listar_Roles();
                    ddlRol.DataTextField = "rol";
                    ddlRol.DataValueField = "id_rol";
                    ddlRol.DataBind();
                    ddlRol.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
                }
            }

            // EDITAR
            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex == GridView1.EditIndex)
            {
                DropDownList ddlEditRol = (DropDownList)e.Row.FindControl("ddlEditRol");

                if (ddlEditRol != null)
                {
                    ddlEditRol.DataSource = rN.Listar_Roles();
                    ddlEditRol.DataTextField = "rol";
                    ddlEditRol.DataValueField = "id_rol";
                    ddlEditRol.DataBind();

                    // 🔥 VALIDAR QUE LA COLUMNA id_rol EXISTA
                    var row = e.Row.DataItem as System.Data.DataRowView;
                    if (row != null && row.DataView.Table.Columns.Contains("id_rol"))
                    {
                        ddlEditRol.SelectedValue = row["id_rol"].ToString();
                    }
                }
            }
        }
    }
}