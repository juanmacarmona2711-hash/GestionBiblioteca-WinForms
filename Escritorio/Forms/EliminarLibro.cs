using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class EliminarLibro : Form
    {
        public EliminarLibro()
        {
            InitializeComponent();
        }

        private string CarpetaImagenes()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes");
        }

        private void MostrarImagen(string ruta)
        {
            if (ruta != null && File.Exists(ruta))
            {
                byte[] bytes = File.ReadAllBytes(ruta);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    pbImagen.Image = Image.FromStream(ms);
                }
                pbImagen.Visible = true;
            }
            else
            {
                pbImagen.Image = null;
                pbImagen.Visible = false;
            }
        }

        private void LimpiarImagen()
        {
            pbImagen.Image = null;
            pbImagen.Visible = false;
        }

        private void EliminarLibro_Load(object sender, EventArgs e)
        {
        }

        private void btBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txCodigo.Text))
            {
                lbMensaje.Text = "Error, debe ingresar el código del libro";
                return;
            }

            SqlConnection objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null)
            {
                lbMensaje.Text = "Error conectando la base de datos";
                return;
            }

            string sql = "SELECT * FROM libros WHERE codigo = " + txCodigo.Text;
            SqlDataReader objTabla = ConexionDB.consulta(sql, objConector);

            LimpiarImagen();

            if (objTabla != null && objTabla.Read())
            {
                txTitulo.Text = objTabla[1].ToString();
                txAutor.Text = objTabla[2].ToString();
                txEstado.Text = objTabla[4].ToString();

                string rutaBD = objTabla["ruta_imagen"] != DBNull.Value
                    ? objTabla["ruta_imagen"].ToString()
                    : null;

                objTabla.Close(); 
                ConexionDB.cerrar(objConector);

                lbMensaje.Text = "Ruta en BD: " + (rutaBD ?? "NULL");

                MostrarImagen(rutaBD);
                lbMensaje.Text = "Libro encontrado";
            }
            else
            {
                objTabla?.Close();
                ConexionDB.cerrar(objConector);
                lbMensaje.Text = "No se encontró el libro";
            }
        }

        private void btEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txCodigo.Text) || string.IsNullOrEmpty(txTitulo.Text) ||
                string.IsNullOrEmpty(txAutor.Text) || string.IsNullOrEmpty(txEstado.Text))
            {
                lbMensaje.Text = "Debe buscar el libro primero para eliminar";
                return;
            }

            string rutaImagen = null;
            SqlConnection objConectorImg = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConectorImg != null)
            {
                string sqlImg = "SELECT ruta_imagen FROM libros WHERE codigo = " + txCodigo.Text;
                SqlDataReader objTabla = ConexionDB.consulta(sqlImg, objConectorImg);
                if (objTabla != null && objTabla.Read())
                {
                    rutaImagen = objTabla["ruta_imagen"] != DBNull.Value
                        ? objTabla["ruta_imagen"].ToString()
                        : null;
                    objTabla.Close();
                }
                objConectorImg.Close();
            }

            SqlConnection objConector1 = ConexionDB.conectar("BibliotecaEscritorio");
            string sqlPrestamos = "DELETE FROM prestamos WHERE codigo_libro = " + txCodigo.Text;
            ConexionDB.operar(sqlPrestamos, objConector1);
            ConexionDB.cerrar(objConector1);

            SqlConnection objConector2 = ConexionDB.conectar("BibliotecaEscritorio");
            string sqlLibro = "DELETE FROM libros WHERE codigo = " + txCodigo.Text;
            int registro = ConexionDB.operar(sqlLibro, objConector2);
            ConexionDB.cerrar(objConector2);

            if (registro > 0)
            {

                if (!string.IsNullOrEmpty(rutaImagen) && File.Exists(rutaImagen))
                {
                    try { File.Delete(rutaImagen); }
                    catch { /* no crítico */ }
                }

                txCodigo.Clear();
                txTitulo.Clear();
                txAutor.Clear();
                txEstado.Clear();
                LimpiarImagen();
                lbMensaje.Text = "Libro eliminado exitosamente";
                txCodigo.Focus();
            }
            else
            {
                lbMensaje.Text = "No se pudo eliminar";
            }
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}