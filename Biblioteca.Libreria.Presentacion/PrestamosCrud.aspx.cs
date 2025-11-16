using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Biblioteca.Libreria.Negocios;
using Biblioteca.Libreria.Entidad;
using System.Data;

namespace Biblioteca.Libreria.Presentacion
{
    public partial class PrestamosCrud : System.Web.UI.Page
    {
        PrestamosE objetoE = new PrestamosE();
        PrestamosN objetoN = new PrestamosN();
        public void mostrar()
        {
            GridView1.DataSource = objetoN.Listar_Prestamos();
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
                TextBox txtUsuario = (TextBox)GridView1.FooterRow.FindControl("txtUsuario");
                TextBox txtLibro = (TextBox)GridView1.FooterRow.FindControl("txtLibro");
                DropDownList ddlDevuelto = (DropDownList)GridView1.FooterRow.FindControl("ddlDevuelto");
                TextBox txtPrestamo = (TextBox)GridView1.FooterRow.FindControl("txtPrestamo");
                TextBox txtDevolucion = (TextBox)GridView1.FooterRow.FindControl("txtDevolucion");

                objetoE.id_usuario = int.Parse(txtUsuario.Text);
                objetoE.id_libro = int.Parse(txtLibro.Text);
                objetoE.devuelto = int.Parse(ddlDevuelto.SelectedValue);
                objetoE.fecha_prestamo = DateTime.Parse(txtPrestamo.Text);
                objetoE.fecha_devolucion = DateTime.Parse(txtDevolucion.Text);

                objetoN.Insertar_Prestamos(objetoE);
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
                    GridView1.DataSource = objetoN.Buscar_Prestamos(objetoE);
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
            objetoE.id_prestamo = int.Parse(id);
            objetoN.Eliminar_Prestamo(objetoE);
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
            TextBox txtUsuario = (TextBox)GridView1.Rows[k].FindControl("txtEditUsuario");
            TextBox txtLibro = (TextBox)GridView1.Rows[k].FindControl("txtEditLibro");
            DropDownList ddlDevuelto = (DropDownList)GridView1.Rows[k].FindControl("ddlEditDevuelto");
            TextBox txtPrestamo = (TextBox)GridView1.Rows[k].FindControl("txtEditPrestamo");
            TextBox txtDevolucion = (TextBox)GridView1.Rows[k].FindControl("txtEditDevolucion");

            objetoE.id_prestamo = id;
            objetoE.id_usuario = int.Parse(txtUsuario.Text);
            objetoE.id_libro = int.Parse(txtLibro.Text);
            objetoE.devuelto = int.Parse(ddlDevuelto.SelectedValue);

            DataSet ds = objetoN.Buscar_Prestamos(objetoE);
            if (ds.Tables[0].Rows.Count > 0)
            {
                // Fecha de nacimiento
                if (!string.IsNullOrWhiteSpace(txtPrestamo.Text))
                    objetoE.fecha_prestamo = DateTime.Parse(txtPrestamo.Text).Date;
                else
                    objetoE.fecha_prestamo = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_prestamo"]);

                // Fecha de fallecimiento
                if (!string.IsNullOrWhiteSpace(txtDevolucion.Text))
                    objetoE.fecha_devolucion = DateTime.Parse(txtDevolucion.Text).Date;
                else
                    objetoE.fecha_devolucion = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_devolucion"]);
            }

            objetoN.Actualizar_Prestamos(objetoE);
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