using System;
using System.Web.UI.WebControls;
using Biblioteca_Virtual.Controllers;

namespace Biblioteca_Virtual.Views
{
    /// <summary>
    /// Vista para consultar, filtrar y gestionar los libros registrados.
    /// Permite ver detalle y eliminar desde el GridView.
    /// Autor: [Tu nombre]
    /// Fecha: 2025
    /// </summary>
    public partial class Consultar : System.Web.UI.Page
    {
        private LibroController _controller = new LibroController();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Cargar la lista completa al entrar por primera vez
            if (!IsPostBack)
            {
                CargarGrilla("");
            }
        }

        // Carga el GridView con la lista filtrada o completa
        private void CargarGrilla(string filtro)
        {
            gvLibros.DataSource = _controller.ObtenerLibros(filtro);
            gvLibros.DataBind();
        }

        // Buscar por código o título
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarGrilla(txtFiltro.Text.Trim());
        }

        // Limpiar filtro y mostrar todos
        protected void btnVerTodos_Click(object sender, EventArgs e)
        {
            txtFiltro.Text = string.Empty;
            CargarGrilla("");
        }

        // Maneja los comandos del GridView: Detalle y Eliminar
        protected void gvLibros_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // Obtener el código del libro según la fila seleccionada
            int index = Convert.ToInt32(e.CommandArgument);
            string codigo = gvLibros.Rows[index].Cells[0].Text;

            if (e.CommandName == "Detalle")
            {
                // Redirigir usando la ruta amigable
                Response.Redirect("~/biblioteca/detalle/" + codigo);
            }
            else if (e.CommandName == "Eliminar")
            {
                // Eliminar el libro mediante el controlador
                bool eliminado = _controller.EliminarLibro(codigo);

                if (eliminado)
                {
                    lblMensaje.Text = "✅ Libro eliminado correctamente.";
                    lblMensaje.CssClass = "mensaje-exito";
                }
                else
                {
                    lblMensaje.Text = "❌ No se pudo eliminar el libro.";
                    lblMensaje.CssClass = "mensaje-error";
                }

                lblMensaje.Visible = true;
                CargarGrilla("");
            }
        }
        // Agrega la confirmación de JavaScript al botón Eliminar de cada fila
        protected void gvLibros_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Buscar el botón Eliminar en la fila (última celda)
                Button btnEliminar = e.Row.Cells[5].Controls[0] as Button;

                if (btnEliminar != null && btnEliminar.CommandName == "Eliminar")
                {
                    // Agregar confirmación antes de ejecutar la eliminación
                    btnEliminar.OnClientClick = "return confirmarEliminar();";
                }
            }
        }
    }
}