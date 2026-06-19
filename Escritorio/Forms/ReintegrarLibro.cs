using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class ReintegrarLibro : Form
    {
        public ReintegrarLibro()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txCodigoLibro.Clear();
            lbMensaje.Text = "";
            txCodigoLibro.Focus();
        }

        private void btReintegrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txCodigoLibro.Text))
            {
                lbMensaje.Text = "Error, debe ingresar el código del libro";
                return;
            }

            SqlConnection objConector = ConexionDB.conectar("BibliotecaEscritorio");

            string sqlLibro = "Select * From libros where codigo = " + txCodigoLibro.Text;
            SqlDataReader objTablaLibro = ConexionDB.consulta(sqlLibro, objConector);

            if (objTablaLibro == null || !objTablaLibro.Read())
            {
                lbMensaje.Text = "El libro no existe ";
                txCodigoLibro.Clear();
                if (objTablaLibro != null) objTablaLibro.Close();
                return;
            }

            string estadoLibro = objTablaLibro["estado"].ToString();
            objTablaLibro.Close();

            if (estadoLibro == "Disponible")
            {
                lbMensaje.Text = "Este libro no está prestado, no se puede reintegrar ";
                txCodigoLibro.Clear();
                return;
            }

            string sqlPrestamo = "Select * From prestamos where codigo_libro = " + txCodigoLibro.Text +
                                 " AND estado_prestamo = 'Activo'";
            SqlDataReader objTablaPrestamo = ConexionDB.consulta(sqlPrestamo, objConector);

            if (objTablaPrestamo == null || !objTablaPrestamo.Read())
            {
                lbMensaje.Text = "No se encontró un préstamo activo para este libro ";
                if (objTablaPrestamo != null) objTablaPrestamo.Close();
                return;
            }

            int idPrestamo = Int32.Parse(objTablaPrestamo["id_prestamo"].ToString());
            objTablaPrestamo.Close();

            string fechaDevolucion = "'" + DateTime.Today.ToString("yyyy-MM-dd") + "'";

            string sqlActualizarPrestamo = "Update prestamos Set estado_prestamo = 'Reintegrado', " +
                                           "fecha_devolucion = " + fechaDevolucion +
                                           " Where id_prestamo = " + idPrestamo;

            int actualizadoPrestamo = ConexionDB.operar(sqlActualizarPrestamo, objConector);

            if (actualizadoPrestamo > 0)
            {

                string sqlActualizarLibro = "Update libros Set estado = 'Disponible' Where codigo = " + txCodigoLibro.Text;
                int actualizadoLibro = ConexionDB.operar(sqlActualizarLibro, objConector);

                if (actualizadoLibro > 0)
                {
                    txCodigoLibro.Clear();
                    lbMensaje.Text = "Libro reintegrado correctamente ";
                }
                else
                {
                    lbMensaje.Text = "Préstamo actualizado pero no se pudo cambiar el estado del libro ";
                }
            }
            else
            {
                lbMensaje.Text = "Error al reintegrar el libro ";
            }
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ReintegrarLibro_Load(object sender, EventArgs e)
        {

        }
    }
}
