using Microsoft.AspNet.FriendlyUrls;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebBiblioteca
{
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            var settings = new FriendlyUrlSettings();
            settings.AutoRedirectMode = RedirectMode.Off; // ← Cambio clave

            routes.EnableFriendlyUrls(settings);
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
        }
    }
}