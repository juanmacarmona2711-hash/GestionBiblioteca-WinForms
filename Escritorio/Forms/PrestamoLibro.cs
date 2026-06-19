using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Escritorio.Forms
{
    public partial class PrestamoLibro : Form
    {
        public PrestamoLibro()
        {
            InitializeComponent();
        }

        private void btPrestamo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txIdentificacionLector.Text) ||
                string.IsNullOrEmpty(txCodigoLibro.Text))
            {
                MessageBox.Show("Error, debe ingresar toda la información solicitada.");
                return;
            }

            SqlConnection objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null) return;

            string sqlLector = "SELECT * FROM lectores WHERE identificacion = '" + txIdentificacionLector.Text + "'";
            SqlDataReader objTablaLector = ConexionDB.consulta(sqlLector, objConector);

            if (objTablaLector == null || !objTablaLector.Read())
            {
                MessageBox.Show("El lector no existe, debe registrarlo primero.");
                txIdentificacionLector.Clear();
                if (objTablaLector != null) objTablaLector.Close();
                ConexionDB.cerrar(objConector);
                return;
            }
            objTablaLector.Close();
            ConexionDB.cerrar(objConector);

            objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null) return;

            string sqlEstado = "SELECT * FROM libros WHERE codigo = " + txCodigoLibro.Text;
            SqlDataReader objTabla = ConexionDB.consulta(sqlEstado, objConector);

            if (objTabla == null || !objTabla.Read())
            {
                MessageBox.Show("El libro no existe.");
                txCodigoLibro.Clear();
                if (objTabla != null) objTabla.Close();
                ConexionDB.cerrar(objConector);
                return;
            }

            string estadoLibro = objTabla["estado"].ToString();
            objTabla.Close();
            ConexionDB.cerrar(objConector);

            if (estadoLibro == "Prestado")
            {
                MessageBox.Show("El libro ya está prestado, no se puede registrar el préstamo.");
                return;
            }

            objConector = ConexionDB.conectar("BibliotecaEscritorio");
            if (objConector == null) return;

            string identificacionLector = "'" + txIdentificacionLector.Text + "'";
            int codigoLibro = Int32.Parse(txCodigoLibro.Text);
            string fechaPrestamo = "'" + dtpFecha.Value.ToString("yyyy-MM-dd") + "'";
            string estadoPrestamo = "'Activo'";

            string sqlPrestamo = "INSERT INTO prestamos (identificacion_lector, codigo_libro, fecha_prestamo, estado_prestamo) " +
                                 "VALUES (" + identificacionLector + ", " + codigoLibro + ", " + fechaPrestamo + ", " + estadoPrestamo + ")";

            int registroPrestamo = ConexionDB.operar(sqlPrestamo, objConector);
            ConexionDB.cerrar(objConector);

            if (registroPrestamo > 0)
            {

                objConector = ConexionDB.conectar("BibliotecaEscritorio");
                if (objConector == null) return;

                string sqlActualizarLibro = "UPDATE libros SET estado = 'Prestado' WHERE codigo = " + codigoLibro;
                int actualizado = ConexionDB.operar(sqlActualizarLibro, objConector);
                ConexionDB.cerrar(objConector);

                if (actualizado > 0)
                {
                    txIdentificacionLector.Clear();
                    txCodigoLibro.Clear();
                    dtpFecha.Value = DateTime.Today;
                    lbMensaje.Text = "Préstamo registrado correctamente.";
                }
                else
                {
                    MessageBox.Show("Préstamo registrado pero no se pudo actualizar el estado del libro.");
                }
            }
            else
            {
                MessageBox.Show("Error al registrar el préstamo.");
            }
        }

        private void btCancelar_Click(object sender, EventArgs e)
        {
            txIdentificacionLector.Clear();
            txCodigoLibro.Clear();
            dtpFecha.Value = DateTime.Today;
            lbMensaje.Text = "";
            txIdentificacionLector.Focus();
        }

        private void btRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PrestamoLibro_Load(object sender, EventArgs e)
        {
        }

    }
}