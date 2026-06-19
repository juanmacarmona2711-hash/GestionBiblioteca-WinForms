using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using WebBiblioteca.Modelo;

namespace WebBiblioteca
{
    public partial class ConsultaLibro : Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            OcultarTodos();
            string criterio = ddlCriterio.SelectedValue;
            string valor    = txBuscar.Text.Trim();

            try
            {
                if (criterio == "codigo")
                    BuscarPorCodigo(valor);
                else
                    BuscarPorTitulo(valor);
            }
            catch (Exception ex)
            {
                pnlNoEncontrado.Visible = true;
                lblNoEncontrado.Text = "Error en la consulta: " + ex.Message;
            }
        }

        private void BuscarPorCodigo(string valor)
        {
            string sql = "SELECT codigo, titulo, autor, ruta_imagen, estado FROM libros WHERE codigo = @v";
            DataTable dt = ConexionDB.ConsultarTabla(sql,
                new[] { new SqlParameter("@v", valor) });

            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                txResCodigo.Text  = r["codigo"].ToString();
                txResTitulo.Text  = r["titulo"].ToString();
                txResAutor.Text   = r["autor"].ToString();
                txResEstado.Text  = r["estado"].ToString();
                imgPortada.ImageUrl = "~/Imagenes/" + r["ruta_imagen"].ToString();
                pnlResultadoCodigo.Visible = true;
            }
            else
            {
                pnlNoEncontrado.Visible = true;
                lblNoEncontrado.Text = $"No se encontró ningún libro con el código '{valor}'.";
            }
        }

        private void BuscarPorTitulo(string valor)
        {
            string sql = "SELECT codigo, titulo, autor, ruta_imagen, estado FROM libros WHERE titulo LIKE @v";
            DataTable dt = ConexionDB.ConsultarTabla(sql,
                new[] { new SqlParameter("@v", "%" + valor + "%") });

            if (dt.Rows.Count > 0)
            {
                gvResultados.DataSource = dt;
                gvResultados.DataBind();
                pnlResultadoLista.Visible = true;
            }
            else
            {
                pnlNoEncontrado.Visible = true;
                lblNoEncontrado.Text = $"No se encontraron libros con el título '{valor}'.";
            }
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txBuscar.Text = "";
            OcultarTodos();
        }

        private void OcultarTodos()
        {
            pnlResultadoCodigo.Visible = false;
            pnlResultadoLista.Visible  = false;
            pnlNoEncontrado.Visible    = false;
        }
    }
}
