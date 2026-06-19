    using System;
    using System.Data;
    using System.Data.SqlClient;
    using System.Web.UI;
    using System.Web.UI.WebControls;
    using WebBiblioteca.Modelo;

    namespace WebBiblioteca
    {
        public partial class MaestroDetalle : Page
        {
            protected void Page_Load(object sender, EventArgs e)
            {
                if (!IsPostBack)
                    CargarLibros("");
            }

            private void CargarLibros(string filtroEstado)
            {
                string sql = "SELECT codigo, titulo, autor, ruta_imagen, estado FROM libros";
                SqlParameter[] param = null;

                if (!string.IsNullOrEmpty(filtroEstado))
                {
                    sql += " WHERE estado = @e";
                    param = new[] { new SqlParameter("@e", filtroEstado) };
                }

                sql += " ORDER BY titulo";

                DataTable dt = ConexionDB.ConsultarTabla(sql, param);
                gvLibros.DataSource = dt;
                gvLibros.DataBind();
            }

            protected void ddlFiltro_Changed(object sender, EventArgs e)
            {
                CargarLibros(ddlFiltro.SelectedValue);
                pnlDetalle.Visible    = false;
                pnlSeleccionar.Visible = true;
            }

            protected void gvLibros_SelectedIndexChanged(object sender, EventArgs e)
            {
                int codigo = (int)gvLibros.SelectedDataKey.Value;
                CargarDetalle(codigo);
            }

            private void CargarDetalle(int codigo)
            {
                string sqlLibro = "SELECT * FROM libros WHERE codigo = @c";
                DataTable dtLibro = ConexionDB.ConsultarTabla(sqlLibro,
                    new[] { new SqlParameter("@c", codigo) });

                if (dtLibro.Rows.Count == 0) return;

                DataRow r = dtLibro.Rows[0];
                lblDetCodigo.Text  = r["codigo"].ToString();
                lblDetTitulo.Text  = r["titulo"].ToString();
                lblDetAutor.Text   = r["autor"].ToString();
                lblDetEstado.Text  = r["estado"].ToString();
                lblDetEstado.CssClass = r["estado"].ToString() == "Disponible"
                    ? "badge badge-disponible fs-6"
                    : "badge badge-prestado fs-6";
            imgDetalle.ImageUrl = "~/Imagenes/" + r["ruta_imagen"].ToString();

            string sqlHist = @"
                    SELECT l.nombre, l.tipo, p.fecha_prestamo, p.fecha_devolucion, p.estado_prestamo
                    FROM prestamos p
                    INNER JOIN lectores l ON p.identificacion_lector = l.identificacion
                    WHERE p.codigo_libro = @c
                    ORDER BY p.fecha_prestamo DESC";

                DataTable dtHist = ConexionDB.ConsultarTabla(sqlHist,
                    new[] { new SqlParameter("@c", codigo) });

                gvHistorial.DataSource = dtHist;
                gvHistorial.DataBind();

                pnlDetalle.Visible    = true;
                pnlSeleccionar.Visible = false;
            }
        }
    }
