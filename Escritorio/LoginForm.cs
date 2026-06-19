using System;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Escritorio;

namespace BibliotecaEscritorio
{
    public partial class LoginForm : Form
    {

        private const string API_URL = "http://localhost:50648/api/usuarios/login";

        public LoginForm()
        {
            InitializeComponent();
            lbMensaje.Visible = false;
        }

        private async void btIngresar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;
            await IntentarLogin();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txUsuario.Text) || string.IsNullOrWhiteSpace(txContraseña.Text))
            {
                MostrarError("Ingrese usuario y clave.");
                return false;
            }
            return true;
        }

        private async Task IntentarLogin()
        {
            btIngresar.Enabled = false;

            try
            {

                bool autenticadoPorApi = await AutenticarPorApi();

                if (!autenticadoPorApi)
                    AutenticarEnBD();
            }
            finally
            {
                btIngresar.Enabled = true;
            }
        }

        private async Task<bool> AutenticarPorApi()
        {
            try
            {
                var credenciales = new
                {
                    usuario = txUsuario.Text.Trim(),
                    clave = txContraseña.Text.Trim()
                };

                string json = JsonConvert.SerializeObject(credenciales);
                var contenido = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpClient cliente = new HttpClient())
                {
                    cliente.Timeout = TimeSpan.FromSeconds(5);

                    HttpResponseMessage respuesta = await cliente.PostAsync(API_URL, contenido);

                    if (respuesta.IsSuccessStatusCode)
                    {

                        string resultado = await respuesta.Content.ReadAsStringAsync();
                        dynamic datos = JsonConvert.DeserializeObject(resultado);

                        string usuario = datos.usuario.ToString();
                        string rol = datos.rol.ToString();

                        AbrirSistema(usuario, rol);
                        return true;
                    }
                    else if (respuesta.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {

                        MostrarError("Usuario o clave incorrectos.");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (TaskCanceledException)
            {

                return false;
            }
            catch (HttpRequestException)
            {

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void AutenticarEnBD()
        {
            try
            {
                string usuario = txUsuario.Text.Trim();
                string clave = txContraseña.Text.Trim();

                string sql = $"SELECT usuario, rol FROM usuarios WHERE usuario = '{usuario}' AND clave = '{clave}'";

                using (var con = ConexionDB.conectar("BibliotecaEscritorio"))
                {
                    if (con == null) { MostrarError("No se pudo conectar a la base de datos."); return; }

                    var reader = ConexionDB.consulta(sql, con);

                    if (reader != null && reader.Read())
                    {
                        string rolBD = reader["rol"].ToString();
                        reader.Close();
                        ConexionDB.cerrar(con);

                        AbrirSistema(usuario, rolBD);
                    }
                    else
                    {
                        MostrarError("Usuario o clave incorrectos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error de conexión: " + ex.Message);
            }
        }
        private void AbrirSistema(string usuario, string rol)
        {
            Sesion.NombreUsuario = usuario;
            Sesion.Rol = rol;

            MDI principal = new MDI();
            principal.Show();
            this.Hide();
        }

        private void MostrarError(string mensaje)
        {
            lbMensaje.Text = mensaje;
            lbMensaje.ForeColor = Color.Red;
            lbMensaje.Visible = true;
        }

        public void LimpiarError(object sender, EventArgs e)
        {
            lbMensaje.Visible = false;
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            txUsuario.Text = "";
            txContraseña.Text = "";
            txUsuario.Focus();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}