using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class ConsultaLibro_code_ : Form
    {
   

        public ConsultaLibro_code_()
        {
            InitializeComponent();
        }

        private string CarpetaImagenes()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes");
        }

        private string BuscarImagen(string codigo)
        {
            string carpeta = CarpetaImagenes();
            string[] extensiones = { ".jpg", ".png", ".jpeg" };
            foreach (string ext in extensiones)
            {
                string ruta = Path.Combine(carpeta, "libro" + codigo + ext);
                if (File.Exists(ruta)) return ruta;
            }
            return null;
        }

        private void MostrarImagen(string ruta)
        {
            if (ruta != null && File.Exists(ruta))
            {
                byte[] bytes = File.ReadAllBytes(ruta);
                using (MemoryStream ms = new MemoryStream(bytes))
                    pbPortadaLibro.Image = Image.FromStream(ms);
                pbPortadaLibro.Visible = true;
            }
            else
            {
                pbPortadaLibro.Image = null;
                pbPortadaLibro.Visible = false;
            }
        }

        private void LimpiarImagen()
        {
            pbPortadaLibro.Image = null;
            pbPortadaLibro.Visible = false;
        }

        private void ConsultaLibro_code__Load(object sender, EventArgs e) { }

        private void btConsul_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txCodigo.Text))
            {
                lbMensaje.Text = "Error, debe ingresar el código del libro.";
                return;
            }

            SqlConnection objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null)
            {
                lbMensaje.Text = "Error conectando la base de datos.";
                return;
            }

            try
            {
                string sql = "SELECT * FROM libros WHERE codigo = " + txCodigo.Text;
                SqlDataReader objTabla = ConexionDB.consulta(sql, objConector);

                LimpiarImagen();

                if (objTabla != null && objTabla.Read())
                {
                    txTitulo.Text = objTabla["titulo"].ToString();
                    txAutor.Text = objTabla["autor"].ToString();
                    txEstado.Text = objTabla["estado"].ToString();
                    lbMensaje.Text = "El libro fue encontrado.";

                    string ruta = BuscarImagen(txCodigo.Text.Trim());
                    MostrarImagen(ruta);
                }
                else
                {
                    txTitulo.Clear();
                    txAutor.Clear();
                    txEstado.Clear();
                    lbMensaje.Text = "El libro no existe.";
                    txCodigo.Focus();
                }
            }
            catch (Exception ex)
            {
                lbMensaje.Text = "Falló la consulta: " + ex.Message;
            }
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            txCodigo.Clear();
            txTitulo.Clear();
            txAutor.Clear();
            txEstado.Clear();
            lbMensaje.Text = "";
            LimpiarImagen();
            txCodigo.Focus();
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbPortadaLibro_Click(object sender, EventArgs e) { }
    }
}