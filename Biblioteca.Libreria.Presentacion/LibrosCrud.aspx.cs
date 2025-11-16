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
    public partial class LibrosCrud : System.Web.UI.Page
    {
        LibrosE objetoE = new LibrosE();
        LibrosN objetoN = new LibrosN();
        AutoresN autN = new AutoresN();
        CategoriasN catN = new CategoriasN();
        public void mostrar()
        {
            GridView1.DataSource = objetoN.Listar_Libros();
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
                TextBox txtTitulo = (TextBox)GridView1.FooterRow.FindControl("txtTitulo");
                DropDownList ddlAutor = (DropDownList)GridView1.FooterRow.FindControl("ddlAutor");
                TextBox txtStock = (TextBox)GridView1.FooterRow.FindControl("txtStock");
                DropDownList ddlCategoria = (DropDownList)GridView1.FooterRow.FindControl("ddlCategoria");
                TextBox txtNumero = (TextBox)GridView1.FooterRow.FindControl("txtNumero");
                TextBox txtPublicacion = (TextBox)GridView1.FooterRow.FindControl("txtPublicacion");
                TextBox txtEditorial = (TextBox)GridView1.FooterRow.FindControl("txtEditorial");
                TextBox txtDescripcion = (TextBox)GridView1.FooterRow.FindControl("txtDescripcion");
                TextBox txtPortada = (TextBox)GridView1.FooterRow.FindControl("txtPortada");

                objetoE.titutlo = txtTitulo.Text;
                objetoE.id_autor = int.Parse(ddlAutor.SelectedValue);
                objetoE.stock = int.Parse(txtStock.Text);
                objetoE.id_categoria = int.Parse(ddlCategoria.SelectedValue);
                objetoE.isbn = txtNumero.Text;
                objetoE.publicacion = int.Parse(txtPublicacion.Text);
                objetoE.editorial = txtEditorial.Text;
                objetoE.descripcion = txtDescripcion.Text;
                objetoE.portada = txtPortada.Text;

                objetoN.Insertar_Libros(objetoE);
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
                    objetoE.id_libro = int.Parse(txtId.Text);
                    GridView1.DataSource = objetoN.Buscar_Libros(objetoE);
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
            objetoE.id_libro = int.Parse(id);
            objetoN.Eliminar_Libros(objetoE);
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
            TextBox txtTitulo = (TextBox)GridView1.Rows[k].FindControl("txtEditTitulo");
            DropDownList ddlAutor = (DropDownList)GridView1.Rows[k].FindControl("ddlEditAutor");
            TextBox txtStock = (TextBox)GridView1.Rows[k].FindControl("txtEditStock");
            DropDownList ddlCategoria = (DropDownList)GridView1.Rows[k].FindControl("ddlEditCategoria");
            TextBox txtNumero = (TextBox)GridView1.Rows[k].FindControl("txtEditNumero");
            TextBox txtPublicacion = (TextBox)GridView1.Rows[k].FindControl("txtEditPublicacion");
            TextBox txtEditorial = (TextBox)GridView1.Rows[k].FindControl("txtEditEditorial");
            TextBox txtDescripcion = (TextBox)GridView1.Rows[k].FindControl("txtEditDescripcion");
            TextBox txtPortada = (TextBox)GridView1.Rows[k].FindControl("txtEditPortada");

            objetoE.id_libro = id;
            objetoE.titutlo = txtTitulo.Text;
            objetoE.id_autor = int.Parse(ddlAutor.SelectedValue);
            objetoE.stock = int.Parse(txtStock.Text);
            objetoE.id_categoria = int.Parse(ddlCategoria.SelectedValue);
            objetoE.isbn = txtNumero.Text;
            objetoE.publicacion = int.Parse(txtPublicacion.Text);
            objetoE.editorial = txtEditorial.Text;
            objetoE.descripcion = txtDescripcion.Text;
            objetoE.portada = txtPortada.Text;

            objetoN.Actualizar_Libros(objetoE);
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
            //Categoria
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                DropDownList ddlCategoria = (DropDownList)e.Row.FindControl("ddlCategoria");

                if (ddlCategoria != null)
                {
                    ddlCategoria.DataSource = catN.Listar_Categorias();
                    ddlCategoria.DataTextField = "categoria";
                    ddlCategoria.DataValueField = "id_categoria";
                    ddlCategoria.DataBind();
                    ddlCategoria.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
                }
            }

            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex == GridView1.EditIndex)
            {
                DropDownList ddlEditCategoria = (DropDownList)e.Row.FindControl("ddlEditCategoria");

                if (ddlEditCategoria != null)
                {
                    ddlEditCategoria.DataSource = catN.Listar_Categorias();
                    ddlEditCategoria.DataTextField = "categoria";
                    ddlEditCategoria.DataValueField = "id_categoria";
                    ddlEditCategoria.DataBind();

                    // 🔥 VALIDAR QUE LA COLUMNA id_rol EXISTA
                    var row = e.Row.DataItem as System.Data.DataRowView;
                    if (row != null && row.DataView.Table.Columns.Contains("id_categoria"))
                    {
                        ddlEditCategoria.SelectedValue = row["id_categoria"].ToString();
                    }
                }
            }

            //Autores
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                DropDownList ddlAutor = (DropDownList)e.Row.FindControl("ddlAutor");

                if (ddlAutor != null)
                {
                    ddlAutor.DataSource = autN.Listar_Autores();
                    ddlAutor.DataTextField = "nombre";
                    ddlAutor.DataValueField = "id_autor";
                    ddlAutor.DataBind();
                    ddlAutor.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
                }
            }

            // EDITAR
            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.RowIndex == GridView1.EditIndex)
            {
                DropDownList ddlEditAutor = (DropDownList)e.Row.FindControl("ddlEditAutor");

                if (ddlEditAutor != null)
                {
                    ddlEditAutor.DataSource = autN.Listar_Autores();
                    ddlEditAutor.DataTextField = "nombre";
                    ddlEditAutor.DataValueField = "id_autor";
                    ddlEditAutor.DataBind();

                    // 🔥 VALIDAR QUE LA COLUMNA id_rol EXISTA
                    var row = e.Row.DataItem as System.Data.DataRowView;
                    if (row != null && row.DataView.Table.Columns.Contains("id_autor"))
                    {
                        ddlEditAutor.SelectedValue = row["id_autor"].ToString();
                    }
                }
            }
        }
    }
}