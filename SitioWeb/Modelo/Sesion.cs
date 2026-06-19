using System.Web;

namespace WebBiblioteca.Modelo
{
    public static class Sesion
    {
        public static void Iniciar(string usuario, string rol)
        {
            HttpContext.Current.Session["Usuario"] = usuario;
            HttpContext.Current.Session["Rol"] = rol;
        }

        public static void Cerrar()
        {
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Session.Abandon();
        }

        public static bool EstaActiva()
        {
            return HttpContext.Current.Session["Usuario"] != null;
        }

        public static string ObtenerUsuario()
        {
            return HttpContext.Current.Session["Usuario"]?.ToString() ?? "";
        }

        public static string ObtenerRol()
        {
            return HttpContext.Current.Session["Rol"]?.ToString() ?? "";
        }

        // Roles: Administrador, Bibliotecario, Invitado
        public static bool EsAdministrador()
        {
            return ObtenerRol() == "Administrador";
        }

        public static bool EsBibliotecario()
        {
            return ObtenerRol() == "Bibliotecario";
        }
    }
}
