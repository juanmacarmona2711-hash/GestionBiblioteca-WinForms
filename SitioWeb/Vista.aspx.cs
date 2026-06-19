using System;
using System.Data;
using System.Web.UI;
using WebBiblioteca.Modelo;

namespace WebBiblioteca
{
    public partial class Vista : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                CargarVista();
        }

        private void CargarVista()
        {

            string sqlVista = @"
                SELECT
                    p.id_prestamo,
                    l.codigo        AS codigo_libro,
                    l.titulo,
                    l.autor,
                    r.identificacion,
                    r.nombre,
                    r.tipo,
                    p.fecha_prestamo
                FROM prestamos p
                INNER JOIN libros   l ON p.codigo_libro          = l.codigo
                INNER JOIN lectores r ON p.identificacion_lector = r.identificacion
                WHERE p.estado_prestamo = 'Activo'
                ORDER BY p.fecha_prestamo ASC";

            DataTable dtVista = ConexionDB.ConsultarTabla(sqlVista);
            gvVista.DataSource = dtVista;
            gvVista.DataBind();
            lblTotal.Text = dtVista.Rows.Count + " préstamos activos";

            string sqlResumen = @"
                SELECT r.tipo, COUNT(*) AS cantidad
                FROM prestamos p
                INNER JOIN lectores r ON p.identificacion_lector = r.identificacion
                WHERE p.estado_prestamo = 'Activo'
                GROUP BY r.tipo";

            DataTable dtResumen = ConexionDB.ConsultarTabla(sqlResumen);
            gvResumen.DataSource = dtResumen;
            gvResumen.DataBind();

            string sqlAntiguos = @"
                SELECT TOP 3 l.titulo, r.nombre, p.fecha_prestamo
                FROM prestamos p
                INNER JOIN libros   l ON p.codigo_libro          = l.codigo
                INNER JOIN lectores r ON p.identificacion_lector = r.identificacion
                WHERE p.estado_prestamo = 'Activo'
                ORDER BY p.fecha_prestamo ASC";

            DataTable dtAntiguos = ConexionDB.ConsultarTabla(sqlAntiguos);
            gvAntiguos.DataSource = dtAntiguos;
            gvAntiguos.DataBind();
        }
    }
}
