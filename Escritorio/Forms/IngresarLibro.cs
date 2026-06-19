using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class IngresarLibro : Form
    {
        private string rutaImagenSeleccionada = null;

        public IngresarLibro()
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

        private void MostrarImagenPreview(string ruta)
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
            rutaImagenSeleccionada = null;
            pbImagen.Image = null;
            pbImagen.Visible = false;
            btImagen.Text = "Agregar imagen (opcional)";
        }

        private void IngresarLibro_Load(object sender, EventArgs e)
        {
        }

        private void btRegistro_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txCodigo.Text) || string.IsNullOrEmpty(txTitulo.Text) ||
                string.IsNullOrEmpty(txAutor.Text) || string.IsNullOrEmpty(txEstado.Text))
            {
                lbMensaje.Text = "Error, debe ingresar toda la información solicitada.";
                return;
            }

            if (!int.TryParse(txCodigo.Text, out int codigo))
            {
                lbMensaje.Text = "El código debe ser un número entero.";
                txCodigo.Focus();
                return;
            }

            SqlConnection objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null) return;

            string sqlCheck = "SELECT * FROM libros WHERE codigo = " + txCodigo.Text;
            SqlDataReader objTabla = ConexionDB.consulta(sqlCheck, objConector);

            if (objTabla != null && objTabla.Read())
            {
                lbMensaje.Text = "El libro ya existe.";
                txCodigo.Clear();
                objTabla.Close();
                ConexionDB.cerrar(objConector);
                return;
            }

            if (objTabla != null) objTabla.Close();
            ConexionDB.cerrar(objConector);

            string nombreArchivo = null;
            string rutaDestinoEscritorio = null;
            string rutaDestinoWeb = null;

            if (!string.IsNullOrEmpty(rutaImagenSeleccionada) && File.Exists(rutaImagenSeleccionada))
            {
                string ext = Path.GetExtension(rutaImagenSeleccionada).ToLower();
                nombreArchivo = "libro" + txCodigo.Text + ext;
                rutaDestinoEscritorio = Path.Combine(CarpetaImagenes(), nombreArchivo);
                rutaDestinoWeb = Path.Combine(CarpetaImagenesWeb(), nombreArchivo);
            }

            objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null) return;

            string titulo = "'" + txTitulo.Text + "'";
            string autor = "'" + txAutor.Text + "'";
            string estado = "'" + txEstado.Text + "'";
            string rutaImagen = nombreArchivo != null ? "'" + nombreArchivo + "'" : "NULL";

            string sql1 = "INSERT INTO libros (codigo, titulo, autor, estado, ruta_imagen) VALUES ("
                + codigo + "," + titulo + "," + autor + "," + estado + "," + rutaImagen + ")";

            int registro = ConexionDB.operar(sql1, objConector);
            ConexionDB.cerrar(objConector);

            if (registro > 0)
            {
                if (rutaDestinoEscritorio != null)
                {
                    try
                    {
                        File.Copy(rutaImagenSeleccionada, rutaDestinoEscritorio, overwrite: true);
                        File.Copy(rutaImagenSeleccionada, rutaDestinoWeb, overwrite: true);
                    }
                    catch (Exception ex)
                    {
                        lbMensaje.Text = "El libro fue registrado pero no se pudo guardar la imagen: " + ex.Message;
                        return;
                    }
                }

                txCodigo.Clear();
                txTitulo.Clear();
                txAutor.Clear();
                txEstado.Clear();
                LimpiarImagen();
                lbMensaje.Text = "Libro registrado correctamente.";
            }
            else
            {
                lbMensaje.Text = "Error al registrar el libro.";
            }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            txCodigo.Clear();
            txTitulo.Clear();
            txAutor.Clear();
            txEstado.Clear();
            lbMensaje.Text = "";
            LimpiarImagen();
            txTitulo.Focus();
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lbMensaje_Click(object sender, EventArgs e)
        {
        }

        private void btImagen_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Seleccionar imagen de portada";
                dlg.Filter = "Imágenes|*.jpg;*.jpeg;*.png|Todos los archivos|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    rutaImagenSeleccionada = dlg.FileName;
                    MostrarImagenPreview(rutaImagenSeleccionada);
                    btImagen.Text = "Cambiar imagen";
                }
            }
        }
    }
}