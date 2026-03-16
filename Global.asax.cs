using System;
using System.Web.Routing;

namespace Biblioteca_Virtual
{
  
    // Clase principal de la aplicación. Configura las rutas amigables al iniciar.
  
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Registrar las rutas amigables al iniciar la aplicación
            RegistrarRutas(RouteTable.Routes);
        }

        private void RegistrarRutas(RouteCollection rutas)
        {
            // Ruta: biblioteca/registrar → Views/Registrar.aspx
            rutas.MapPageRoute(
                routeName: "Registrar",
                routeUrl: "biblioteca/registrar",
                physicalFile: "~/Views/Registrar.aspx"
            );

            // Ruta: biblioteca/consultar → Views/Consultar.aspx
            rutas.MapPageRoute(
                routeName: "Consultar",
                routeUrl: "biblioteca/consultar",
                physicalFile: "~/Views/Consultar.aspx"
            );

            // Ruta: biblioteca/detalle/{codigo} → Views/Detalle.aspx
            rutas.MapPageRoute(
                routeName: "Detalle",
                routeUrl: "biblioteca/detalle/{codigo}",
                physicalFile: "~/Views/Detalle.aspx"
            );
        }
    }
}