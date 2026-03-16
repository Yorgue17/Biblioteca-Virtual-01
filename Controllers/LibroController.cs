using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Biblioteca_Virtual.Models;
using System.Web.Mvc;

namespace Biblioteca_Virtual.Controllers
{
    public class LibroController
    {
        // Controlador principal de la Biblioteca Virtual.
        // Maneja las operaciones: Registrar, Listar, Detalle y Eliminar libros.
        // Aplica el patrón MVC dentro de ASP.NET Web Forms.
    
        
            private static List<Libro> _listaLibros = new List<Libro>();

            [System.Web.Mvc.HttpGet]
            [System.Web.Mvc.ActionName("Registrar")]
            public Libro ObtenerFormularioRegistro()
            {
                return new Libro();
            }

            [System.Web.Mvc.HttpPost]
            [System.Web.Mvc.ActionName("Registrar")]
            public bool GuardarLibro(Libro libro)
            {
                bool codigoExiste = _listaLibros.Any(l => l.Codigo == libro.Codigo);
                if (codigoExiste) return false;

                _listaLibros.Add(libro);
                return true;
            }

            [System.Web.Mvc.HttpGet]
            [System.Web.Mvc.ActionName("Consultar")]
            public List<Libro> ObtenerLibros(string filtro = "")
            {
                if (string.IsNullOrEmpty(filtro))
                    return _listaLibros;

                return _listaLibros
                    .Where(l => l.Codigo.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0
                             || l.Titulo.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            [System.Web.Mvc.HttpGet]
            [System.Web.Mvc.ActionName("Detalle")]
            public Libro ObtenerDetalle(string codigo)
            {
                return _listaLibros.FirstOrDefault(l => l.Codigo == codigo);
            }

            [System.Web.Mvc.HttpPost]
            [System.Web.Mvc.ActionName("Eliminar")]
            public bool EliminarLibro(string codigo)
            {
                Libro libro = _listaLibros.FirstOrDefault(l => l.Codigo == codigo);
                if (libro == null) return false;

                _listaLibros.Remove(libro);
                return true;
            }

            [System.Web.Mvc.NonAction]
            public bool ListaVacia()
            {
                return _listaLibros.Count == 0;
            }
    }

}



