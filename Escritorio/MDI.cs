using BibliotecaEscritorio;
using Escritorio.Forms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Escritorio
{
    public partial class MDI : Form
    {
        public MDI()
        {
            InitializeComponent();
            this.Text = "Biblioteca La Analfabeta - " + Sesion.NombreUsuario + " (" + Sesion.Rol + ")";
            ConfigurarPermisos();
        }

        private void ConfigurarPermisos()
        {
            try
            {
                consultaToolStripMenuItem.Enabled = false;
                actualizaciónToolStripMenuItem.Enabled = false;
                novedadesToolStripMenuItem.Enabled = false;

                if (!Sesion.EstaActiva())
                    throw new Exception("La sesión no está activa. Por favor, inicie sesión nuevamente.");

                string rol = Sesion.Rol.Trim().ToLower();

                switch (rol)
                {
                    case "administrador":
                        consultaToolStripMenuItem.Enabled = true;
                        actualizaciónToolStripMenuItem.Enabled = true;
                        novedadesToolStripMenuItem.Enabled = false;
                        break;

                    case "bibliotecario":
                        consultaToolStripMenuItem.Enabled = true;
                        actualizaciónToolStripMenuItem.Enabled = true;
                        novedadesToolStripMenuItem.Enabled = true;
                        break;

                    case "invitado":
                        consultaToolStripMenuItem.Enabled = true;
                        actualizaciónToolStripMenuItem.Enabled = false;
                        novedadesToolStripMenuItem.Enabled = false;
                        break;

                    default:
                        throw new Exception($"El rol detectado ('{Sesion.Rol}') no existe en el sistema.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de Acceso: " + ex.Message, "Alerta de Seguridad",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void MDI_Load(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is MdiClient)
                {
                    control.BackColor = Color.FromArgb(44, 62, 80);
                    break;
                }
            }
        }

        private void cerrarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm objNp = new LoginForm();
            objNp.Show();
            this.Close();
        }

        private void salirToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void consultaPorCodigoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaLibro_code_ objCpC = new ConsultaLibro_code_();
            objCpC.MdiParent = this;
            objCpC.Show();
        }

        private void consultaPorNombreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ConsultaLibro_Nombre_ objCpN = new ConsultaLibro_Nombre_();
            objCpN.MdiParent = this;
            objCpN.Show();
        }

        private void prestarUnLibroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrestamoLibro objPl = new PrestamoLibro();
            objPl.MdiParent = this;
            objPl.Show();
        }

        private void reintegrarUnLibroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReintegrarLibro objRl = new ReintegrarLibro();
            objRl.MdiParent = this;
            objRl.Show();
        }

        private void ingresarNuevoLibroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IngresarLibro objIl = new IngresarLibro();
            objIl.MdiParent = this;
            objIl.Show();
        }

        private void eliminarLibroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EliminarLibro objEl = new EliminarLibro();
            objEl.MdiParent = this;
            objEl.Show();
        }

        private void cambiarDatosDeLibroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Actualizar objAl = new Actualizar();
            objAl.MdiParent = this;
            objAl.Show();
        }
    }
}