using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class Actualizar : Form
    {
        private string rutaImagenNueva = null;

        public Actualizar()
        {
            InitializeComponent();
        }

        private string CarpetaImagenes()
        {
            string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imagenes");
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);
            return carpeta;
        }

        private string CarpetaImagenesWeb()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string solucion = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\"));
            string carpetaWeb = Path.Combine(solucion, "SitioWeb", "Imagenes");
            if (!Directory.Exists(carpetaWeb))
                Directory.CreateDirectory(carpetaWeb);
            return carpetaWeb;
        }

        private string BuscarImagen(string codigo)
        {
            string carpeta = CarpetaImagenes();
            foreach (string ext in new[] { ".jpg", ".png", ".jpeg" })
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
                    pbPortada.Image = Image.FromStream(ms);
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
            rutaImagenNueva = null;
            pbPortada.Image = null;
            pbPortada.Visible = false;
            btImagen.Enabled = false;
        }

        private void Actualizar_Load(object sender, EventArgs e) { }

        private void btBuscar_Click_1(object sender, EventArgs e)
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

            string sql = "Select * From libros where codigo = " + txCodigo.Text;
            SqlDataReader objTabla = ConexionDB.consulta(sql, objConector);

            LimpiarImagen();

            if (objTabla != null && objTabla.Read())
            {
                txTitulo.Text = objTabla[1].ToString();
                txAutor.Text = objTabla[2].ToString();
                txEstado.Text = objTabla[4].ToString();

                string ruta = BuscarImagen(txCodigo.Text.Trim());
                MostrarImagen(ruta);

                btImagen.Enabled = true;

                lbMensaje.Text = "Libro encontrado";
            }
            else
            {
                lbMensaje.Text = "No se encontró el libro";
            }
        }

        private void btActualizar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txCodigo.Text) || string.IsNullOrEmpty(txTitulo.Text) ||
                string.IsNullOrEmpty(txAutor.Text) || string.IsNullOrEmpty(txEstado.Text))
            {
                lbMensaje.Text = "Debe buscar el libro primero para actualizar";
                return;
            }

            string nombreArchivo = null;
            string rutaDestinoEscritorio = null;
            string rutaDestinoWeb = null;

            if (!string.IsNullOrEmpty(rutaImagenNueva) && File.Exists(rutaImagenNueva))
            {
                string extNueva = Path.GetExtension(rutaImagenNueva).ToLower();
                nombreArchivo = "libro" + txCodigo.Text + extNueva;
                rutaDestinoEscritorio = Path.Combine(CarpetaImagenes(), nombreArchivo);
                rutaDestinoWeb = Path.Combine(CarpetaImagenesWeb(), nombreArchivo);
            }

            SqlConnection objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null) return;

            string sql;
            if (nombreArchivo != null)
            {
                sql = "UPDATE libros SET " +
                      "titulo = '" + txTitulo.Text + "'," +
                      "autor = '" + txAutor.Text + "'," +
                      "estado = '" + txEstado.Text + "'," +
                      "ruta_imagen = '" + nombreArchivo + "' " +
                      "WHERE codigo = " + txCodigo.Text;
            }
            else
            {
                sql = "UPDATE libros SET " +
                      "titulo = '" + txTitulo.Text + "'," +
                      "autor = '" + txAutor.Text + "'," +
                      "estado = '" + txEstado.Text + "' " +
                      "WHERE codigo = " + txCodigo.Text;
            }

            int registro = ConexionDB.operar(sql, objConector);
            ConexionDB.cerrar(objConector);

            if (registro > 0)
            {
                if (nombreArchivo != null)
                {
                    try
                    {

                        foreach (string ext in new[] { ".jpg", ".png", ".jpeg" })
                        {
                            string antiguaEsc = Path.Combine(CarpetaImagenes(), "libro" + txCodigo.Text + ext);
                            string antiguaWeb = Path.Combine(CarpetaImagenesWeb(), "libro" + txCodigo.Text + ext);
                            if (File.Exists(antiguaEsc)) File.Delete(antiguaEsc);
                            if (File.Exists(antiguaWeb)) File.Delete(antiguaWeb);
                        }

                        File.Copy(rutaImagenNueva, rutaDestinoEscritorio, overwrite: true);
                        File.Copy(rutaImagenNueva, rutaDestinoWeb, overwrite: true);
                    }
                    catch (Exception ex)
                    {
                        lbMensaje.Text = "Datos actualizados pero no se pudo guardar la imagen: " + ex.Message;
                        return;
                    }
                }

                txCodigo.Clear();
                txTitulo.Clear();
                txAutor.Clear();
                txEstado.Clear();
                LimpiarImagen();
                lbMensaje.Text = "Libro actualizado exitosamente";
                txCodigo.Focus();
            }
            else
            {
                lbMensaje.Text = "No se pudo actualizar";
            }
        }

        private void btBorrar_Click_1(object sender, EventArgs e)
        {
            txCodigo.Clear();
            txTitulo.Clear();
            txAutor.Clear();
            txEstado.Clear();
            lbMensaje.Text = "";
            LimpiarImagen();
            txCodigo.Focus();
        }

        private void btRegresar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btImagen_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Seleccionar nueva imagen de portada";
                dlg.Filter = "Imágenes|*.jpg;*.jpeg;*.png|Todos los archivos|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    rutaImagenNueva = dlg.FileName;
                    MostrarImagen(rutaImagenNueva);
                }
            }
        }
    }
}