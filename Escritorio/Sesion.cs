using System;

namespace BibliotecaEscritorio
{
    public class Sesion
    {
        public static string NombreUsuario { get; set; }
        public static string Rol { get; set; }

        public static bool EstaActiva()
        {
            return !string.IsNullOrEmpty(NombreUsuario) && !string.IsNullOrEmpty(Rol);
        }
        public static bool TieneRol(string rol)
        {
            return !string.IsNullOrEmpty(Rol) &&
                   Rol.Trim().Equals(rol.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        public static bool EsAdministrador() => TieneRol("Administrador");
        public static bool EsBibliotecario() => TieneRol("Bibliotecario");
        public static bool EsInvitado() => TieneRol("Invitado");
    }
}