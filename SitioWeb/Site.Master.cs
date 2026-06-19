using System;
using System.Web.UI;
using WebBiblioteca.Modelo;

namespace WebBiblioteca
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Sesion.EstaActiva())
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            lblUsuario.Text = Sesion.ObtenerUsuario();
            lblRol.Text = Sesion.ObtenerRol();

            pnlBibliotecario.Visible = Sesion.EsBibliotecario();
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Sesion.Cerrar();
            Response.Redirect("~/Login.aspx");
        }
    }
}
