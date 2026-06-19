using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using WebBiblioteca.Modelo;

namespace WebBiblioteca
{
    public partial class Prestamo : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Sesion.EsBibliotecario())
            {
                pnlContenido.Visible = false;
                pnlSinAcceso.Visible = true;
                return;
            }

            if (!IsPostBack)
                CargarHistorial();
        }

        protected void btnVerificarLibro_Click(object sender, EventArgs e)
        {
            pnlInfoLibro.Visible = false;
            string cod = txPresCodigo.Text.Trim();
            if (string.IsNullOrEmpty(cod)) return;

            DataTable dt = ConexionDB.ConsultarTabla(
                "SELECT titulo, estado FROM libros WHERE codigo = @c",
                new[] { new SqlParameter("@c", cod) });

            if (dt.Rows.Count == 0)
            {
                Alerta("No se encontró el libro con código " + cod, "danger");
                return;
            }

            lblInfoLibro.Text = dt.Rows[0]["titulo"].ToString();
            lblInfoEstado.Text = dt.Rows[0]["estado"].ToString();
            pnlInfoLibro.Visible = true;
        }

        protected void btnPrestar_Click(object sender, EventArgs e)
        {
            string cod = txPresCodigo.Text.Trim();
            string lector = txPresLector.Text.Trim();

            if (string.IsNullOrEmpty(cod) || string.IsNullOrEmpty(lector))
            {
                Alerta("Debes ingresar el código del libro y la identificación del lector.", "warning");
                return;
            }

            try
            {

                DataTable dtLib = ConexionDB.ConsultarTabla(
                    "SELECT estado FROM libros WHERE codigo = @c",
                    new[] { new SqlParameter("@c", cod) });

                if (dtLib.Rows.Count == 0) { Alerta("Libro no encontrado.", "danger"); return; }
                if (dtLib.Rows[0]["estado"].ToString() != "Disponible")
                { Alerta("El libro no está disponible.", "warning"); return; }


                DataTable dtLect = ConexionDB.ConsultarTabla(
                    "SELECT identificacion FROM lectores WHERE identificacion = @i",
                    new[] { new SqlParameter("@i", lector) });

                if (dtLect.Rows.Count == 0) { Alerta("Lector no registrado en el sistema.", "danger"); return; }


                string sqlIns = @"
                    INSERT INTO prestamos (identificacion_lector, codigo_libro, fecha_prestamo, estado_prestamo)
                    VALUES (@i, @c, GETDATE(), 'Activo')";
                ConexionDB.Operar(sqlIns, new[]
                {
                    new SqlParameter("@i", lector),
                    new SqlParameter("@c", cod)
                });

                ConexionDB.Operar("UPDATE libros SET estado = 'Prestado' WHERE codigo = @c",
                    new[] { new SqlParameter("@c", cod) });

                txPresCodigo.Text = "";
                txPresLector.Text = "";
                pnlInfoLibro.Visible = false;
                Alerta(" Préstamo registrado correctamente.", "success");
                CargarHistorial();
            }
            catch (Exception ex)
            {
                Alerta("Error al registrar el préstamo: " + ex.Message, "danger");
            }
        }

        protected void btnVerificarDevol_Click(object sender, EventArgs e)
        {
            pnlInfoDevol.Visible = false;
            string cod = txReinCodigo.Text.Trim();
            if (string.IsNullOrEmpty(cod)) return;

            string sql = @"
                SELECT TOP 1 p.id_prestamo, l.titulo, r.nombre, p.fecha_prestamo
                FROM prestamos p
                INNER JOIN libros   l ON p.codigo_libro          = l.codigo
                INNER JOIN lectores r ON p.identificacion_lector = r.identificacion
                WHERE l.codigo = @c AND p.estado_prestamo = 'Activo'
                ORDER BY p.fecha_prestamo DESC";

            DataTable dt = ConexionDB.ConsultarTabla(sql,
                new[] { new SqlParameter("@c", cod) });

            if (dt.Rows.Count == 0)
            {
                Alerta("No hay préstamo activo para el libro con código " + cod, "warning");
                return;
            }

            hfPrestamoId.Value = dt.Rows[0]["id_prestamo"].ToString();
            lblInfoDevLibro.Text = dt.Rows[0]["titulo"].ToString();
            lblInfoDevLector.Text = dt.Rows[0]["nombre"].ToString();
            lblInfoDevFecha.Text = Convert.ToDateTime(dt.Rows[0]["fecha_prestamo"]).ToString("dd/MM/yyyy");
            pnlInfoDevol.Visible = true;
        }

        protected void btnReintegrar_Click(object sender, EventArgs e)
        {
            string prestamoId = hfPrestamoId.Value;
            string cod = txReinCodigo.Text.Trim();

            if (string.IsNullOrEmpty(prestamoId))
            {
                Alerta("Primero verifica el libro a devolver.", "warning");
                return;
            }

            try
            {

                ConexionDB.Operar(@"
                    UPDATE prestamos
                    SET estado_prestamo = 'Reintegrado', fecha_devolucion = GETDATE()
                    WHERE id_prestamo = @id",
                    new[] { new SqlParameter("@id", prestamoId) });

                ConexionDB.Operar("UPDATE libros SET estado = 'Disponible' WHERE codigo = @c",
                    new[] { new SqlParameter("@c", cod) });

                txReinCodigo.Text = "";
                hfPrestamoId.Value = "";
                pnlInfoDevol.Visible = false;
                Alerta("✔ Libro reintegrado correctamente.", "success");
                CargarHistorial();
            }
            catch (Exception ex)
            {
                Alerta("Error al reintegrar: " + ex.Message, "danger");
            }
        }

        private void CargarHistorial()
        {
            string sql = @"
                SELECT TOP 10
                    p.id_prestamo, l.titulo, r.nombre,
                    p.fecha_prestamo, p.fecha_devolucion, p.estado_prestamo
                FROM prestamos p
                INNER JOIN libros   l ON p.codigo_libro          = l.codigo
                INNER JOIN lectores r ON p.identificacion_lector = r.identificacion
                ORDER BY p.id_prestamo DESC";

            gvHistorial.DataSource = ConexionDB.ConsultarTabla(sql);
            gvHistorial.DataBind();
        }

        private void Alerta(string mensaje, string tipo)
        {
            pnlMensaje.Visible = true;
            pnlMensaje.CssClass = "alert alert-" + tipo + " mb-3";
            lblMensaje.Text = mensaje;
        }
    }
}
