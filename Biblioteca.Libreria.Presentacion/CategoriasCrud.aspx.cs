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
    public partial class CategoriasCrud : System.Web.UI.Page
    {
        CategoriasE objetoE = new CategoriasE();
        CategoriasN objetoN = new CategoriasN();
        public void mostrar()
        {
            GridView1.DataSource = objetoN.Listar_Categorias();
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
                TextBox txtCategoria = (TextBox)GridView1.FooterRow.FindControl("txtCategoria");

                objetoE.categoria = txtCategoria.Text;

                objetoN.Insertar_Categorias(objetoE);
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
                    objetoE.id_categoria = int.Parse(txtId.Text);
                    GridView1.DataSource = objetoN.Buscar_Categorias(objetoE);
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
            objetoE.id_categoria = int.Parse(id);
            objetoN.Eliminar_Categoria(objetoE);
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
            TextBox txtCategoria = (TextBox)GridView1.Rows[k].FindControl("txtEditCategoria");


            objetoE.id_categoria = id;
            objetoE.categoria = txtCategoria.Text;

            objetoN.Actualizar_Categorias(objetoE);
            GridView1.EditIndex = -1;
            mostrar();
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            mostrar();
        }
    }
}