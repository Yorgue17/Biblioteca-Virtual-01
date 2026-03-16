using System;
using Biblioteca_Virtual.Controllers;
using Biblioteca_Virtual.Models;

namespace Biblioteca_Virtual.Views
{
 
    // Vista que muestra los datos completos de un libro seleccionado.
    // Recibe el código del libro por QueryString desde la vista Consultar.
   
    public partial class Detalle : System.Web.UI.Page
    {
        private LibroController _controller = new LibroController();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Obtener el código del libro desde la URL
                string codigo = Request.QueryString["codigo"];

                if (string.IsNullOrEmpty(codigo))
                {
                    MostrarMensaje("❌ No se proporcionó un código de libro.");
                    return;
                }

                // Buscar el libro mediante el controlador
                Libro libro = _controller.ObtenerDetalle(codigo);

                if (libro == null)
                {
                    // Libro no encontrado, mostrar mensaje informativo
                    MostrarMensaje("⚠️ No se encontró ningún libro con el código: " + codigo);
                }
                else
                {
                    // Mostrar los datos completos del libro
                    lblCodigo.Text = libro.Codigo;
                    lblTitulo.Text = libro.Titulo;
                    lblAutor.Text = libro.Autor;
                    lblFecha.Text = libro.FechaPublicacion.ToString("dd/MM/yyyy");

                    pnlDetalle.Visible = true;
                }
            }
        }

        // Muestra un mensaje informativo cuando el libro no se encuentra
        private void MostrarMensaje(string texto)
        {
            lblMensaje.Text = texto;
            lblMensaje.CssClass = "mensaje-error";
            lblMensaje.Visible = true;
        }

        // Regresa a la vista de consulta
        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Views/Consultar.aspx");
        }
    }
}