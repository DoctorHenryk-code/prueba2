using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Biblioteca.Libreria.Negocios;
using Biblioteca.Libreria.Entidad;

namespace Biblioteca.Libreria.Presentacion
{
    public partial class AutoresCrud : System.Web.UI.Page
    {
        AutoresE objetoE = new AutoresE();
        AutoresN objetoN = new AutoresN();
        public void mostrar()
        {
            GridView1.DataSource = objetoN.Listar_Autores();
            GridView1.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if(Page.IsPostBack) { return; }
            mostrar();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Insertar")
            {
                TextBox txtNombre = (TextBox)GridView1.FooterRow.FindControl("txtNombre");
                TextBox txtNacionalidad = (TextBox)GridView1.FooterRow.FindControl("txtNacionalidad");
                TextBox txtBiografia = (TextBox)GridView1.FooterRow.FindControl("txtBiografia");
                TextBox txtNacimiento = (TextBox)GridView1.FooterRow.FindControl("txtNacimiento");
                TextBox txtFallecimiento = (TextBox)GridView1.FooterRow.FindControl("txtFallecimiento");
                TextBox txtGenero = (TextBox)GridView1.FooterRow.FindControl("txtGenero");
                TextBox txtIdioma = (TextBox)GridView1.FooterRow.FindControl("txtIdioma");
                TextBox txtFoto = (TextBox)GridView1.FooterRow.FindControl("txtFoto");

                objetoE.nombre = txtNombre.Text;
                objetoE.nacionalidad = txtNacionalidad.Text;
                objetoE.biografia = txtBiografia.Text;
                objetoE.fecha_nacimiento = DateTime.Parse(txtNacimiento.Text).Date;
                objetoE.fecha_fallecimiento = DateTime.Parse(txtFallecimiento.Text).Date;
                objetoE.genero_literario = txtGenero.Text;
                objetoE.idioma = txtIdioma.Text;
                objetoE.foto = txtFoto.Text;

                objetoN.Insertar_Autores(objetoE);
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
                    objetoE.id_autor = int.Parse(txtId.Text);
                    GridView1.DataSource = objetoN.Buscar_Autores(objetoE);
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
            objetoE.id_autor = int.Parse(id);
            objetoN.Eliminar_Autores(objetoE);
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
            TextBox txtNacionalidad = (TextBox)GridView1.Rows[k].FindControl("txtEditNacionalidad");
            TextBox txtBiografia = (TextBox)GridView1.Rows[k].FindControl("txtEditBiografia");
            TextBox txtNacimiento = (TextBox)GridView1.Rows[k].FindControl("txtEditNacimiento");
            TextBox txtFallecimiento = (TextBox)GridView1.Rows[k].FindControl("txtEditFallecimiento");
            TextBox txtGenero = (TextBox)GridView1.Rows[k].FindControl("txtEditGenero");
            TextBox txtIdioma = (TextBox)GridView1.Rows[k].FindControl("txtEditIdioma");
            TextBox txtFoto = (TextBox)GridView1.Rows[k].FindControl("txtEditFoto");


            objetoE.id_autor = id;
            objetoE.nombre = txtNombre.Text;
            objetoE.nacionalidad = txtNacionalidad.Text;
            objetoE.biografia = txtBiografia.Text;

            DataSet ds = objetoN.Buscar_Autores(objetoE);
            if (ds.Tables[0].Rows.Count > 0)
            {
                // Fecha de nacimiento
                if (!string.IsNullOrWhiteSpace(txtNacimiento.Text))
                    objetoE.fecha_nacimiento = DateTime.Parse(txtNacimiento.Text).Date;
                else
                    objetoE.fecha_nacimiento = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_nacimiento"]);

                // Fecha de fallecimiento
                if (!string.IsNullOrWhiteSpace(txtFallecimiento.Text))
                    objetoE.fecha_fallecimiento = DateTime.Parse(txtFallecimiento.Text).Date;
                else
                    objetoE.fecha_fallecimiento = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_fallecimiento"]);
            }

            objetoE.genero_literario = txtGenero.Text;
            objetoE.idioma = txtIdioma.Text;
            objetoE.foto = txtFoto.Text;

            objetoN.Actualizar_Autores(objetoE);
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