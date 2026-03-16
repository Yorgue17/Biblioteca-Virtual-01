using System;
using Biblioteca_Virtual.Controllers;
using Biblioteca_Virtual.Models;

namespace Biblioteca_Virtual.Views
{
   
    // Vista para registrar un nuevo libro en la biblioteca.
   // Se comunica con LibroController para guardar en la lista en memoria.
   
   
    public partial class Registrar : System.Web.UI.Page
    {
        private LibroController _controller = new LibroController();

        protected void Page_Load(object sender, EventArgs e)
        {
            // No se necesita lógica en la carga inicial
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Construir el objeto Libro con los datos del formulario
            Libro libro = new Libro
            {
                Codigo = txtCodigo.Text.Trim(),
                Titulo = txtTitulo.Text.Trim(),
                Autor = txtAutor.Text.Trim(),
                FechaPublicacion = DateTime.Parse(txtFecha.Text)
            };

            // Enviar al controlador para guardar
            bool guardado = _controller.GuardarLibro(libro);

            if (guardado)
            {
                // Mostrar mensaje de éxito y limpiar el formulario
                lblMensaje.Text = "✅ Libro registrado correctamente.";
                lblMensaje.CssClass = "mensaje-exito";
                lblMensaje.Visible = true;
                LimpiarFormulario();
            }
            else
            {
                // Mostrar mensaje de error si el código ya existe
                lblMensaje.Text = "❌ Ya existe un libro con ese código.";
                lblMensaje.CssClass = "mensaje-error";
                lblMensaje.Visible = true;
            }
        }

        private void LimpiarFormulario()
        {
            txtCodigo.Text = string.Empty;
            txtTitulo.Text = string.Empty;
            txtAutor.Text = string.Empty;
            txtFecha.Text = string.Empty;
        }
    }
}