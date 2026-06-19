using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class ConsultaLibro_Nombre_ : Form
    {

        public ConsultaLibro_Nombre_()
        {
            InitializeComponent();
            
        }
        private string CarpetaImagenes()
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(appDir, "Imagenes");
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
            if (pbPortada == null) return;

            if (ruta != null && File.Exists(ruta))
            {
                byte[] bytes = File.ReadAllBytes(ruta);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    pbPortada.Image = Image.FromStream(ms);
                }
                pbPortada.Visible = true;
            }
            else
            {
                pbPortada.Image = null;
                pbPortada.Visible = false;
            }
        }

        private void LimpiarImagen()
        {
            if (pbPortada != null)
            {
                pbPortada.Image = null;
                pbPortada.Visible = false;
            }
        }

        private void ConsultaLibro_Nombre__Load(object sender, EventArgs e)
        {
        }

        private void btConsul_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txNom.Text))
            {
                MessageBox.Show("Debe ingresar el título del libro.");
                return;
            }

            SqlConnection objConectar = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConectar == null) return;

            string sql = "SELECT * FROM libros WHERE titulo = '" + txNom.Text + "'";
            SqlDataReader objTabla = ConexionDB.consulta(sql, objConectar);

            try
            {
                txResultados.Clear();
                LimpiarImagen();
                bool encontrado = false;
                string primerCodigo = null;

                while (objTabla.Read())
                {
                    encontrado = true;
                    string codigo = objTabla[0].ToString();

                    if (primerCodigo == null)
                        primerCodigo = codigo;

                    txResultados.Text +=
                        "Código: " + codigo +
                        " | Título: " + objTabla[1].ToString() +
                        " | Autor: " + objTabla[2].ToString() +
                        " | Estado: " + objTabla[4].ToString() +
                        Environment.NewLine;
                }

                if (encontrado)
                {
                    lbMensaje.Text = "Libros encontrados...";


                    string ruta = BuscarImagen(primerCodigo);
                    MostrarImagen(ruta);
                }
                else
                {
                    lbMensaje.Text = "El libro no existe...";
                    txNom.Focus();
                }
            }
            catch (Exception ep)
            {
                MessageBox.Show("Fallo una consulta..." + ep.Message);
            }
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            txNom.Clear();
            txResultados.Clear();
            lbMensaje.Text = "";
            LimpiarImagen();
            txNom.Focus();
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
