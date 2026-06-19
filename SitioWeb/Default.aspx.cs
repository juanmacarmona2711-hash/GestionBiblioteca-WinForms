using System;
using System.Data;
using System.Web.UI;
using WebBiblioteca.Modelo;

namespace WebBiblioteca
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarEstadisticas();
        }

        private void CargarEstadisticas()
        {
            try
            {
                DataTable dtLib = ConexionDB.ConsultarTabla("SELECT COUNT(*) AS total FROM libros");
                lblTotalLibros.Text = dtLib.Rows[0]["total"].ToString();

                DataTable dtDisp = ConexionDB.ConsultarTabla(
                    "SELECT COUNT(*) AS total FROM libros WHERE estado = 'Disponible'");
                lblDisponibles.Text = dtDisp.Rows[0]["total"].ToString();

                DataTable dtPrest = ConexionDB.ConsultarTabla(
                    "SELECT COUNT(*) AS total FROM libros WHERE estado = 'Prestado'");
                lblPrestados.Text = dtPrest.Rows[0]["total"].ToString();

                DataTable dtLect = ConexionDB.ConsultarTabla("SELECT COUNT(*) AS total FROM lectores");
                lblLectores.Text = dtLect.Rows[0]["total"].ToString();

                string sqlPrestamos = @"
                    SELECT TOP 5 l.titulo, r.nombre, p.fecha_prestamo
                    FROM prestamos p
                    INNER JOIN libros l   ON p.codigo_libro          = l.codigo
                    INNER JOIN lectores r ON p.identificacion_lector = r.identificacion
                    WHERE p.estado_prestamo = 'Activo'
                    ORDER BY p.fecha_prestamo DESC";

                DataTable dtUlt = ConexionDB.ConsultarTabla(sqlPrestamos);
                gvUltimosPrestamos.DataSource = dtUlt;
                gvUltimosPrestamos.DataBind();
            }
            catch (Exception ex)
            {
                lblTotalLibros.Text = lblDisponibles.Text = lblPrestados.Text = lblLectores.Text = "-";
            }
        }
    }
}
