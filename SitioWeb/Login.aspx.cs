using System;
using System.Data;
using System.Data.SqlClient;
using System.Net.Http;
using System.Text;
using System.Web.UI;
using WebBiblioteca.Modelo;

namespace WebBiblioteca
{
    public partial class Login : Page
    {
        private const string API_URL = "http://localhost:50648/api/usuarios/login";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && Sesion.EstaActiva())
                Response.Redirect("~/Default.aspx", false);
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txUsuario.Text.Trim();
            string clave = txClave.Text.Trim();

            bool autenticadoPorApi = AutenticarPorApi(usuario, clave);

            if (!autenticadoPorApi)
                AutenticarEnBD(usuario, clave);
        }
        private bool AutenticarPorApi(string usuario, string clave)
        {
            try
            {
                var credenciales = new { usuario = usuario, clave = clave };
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(credenciales);
                var contenido = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpClient cliente = new HttpClient())
                {
                    cliente.Timeout = TimeSpan.FromSeconds(5);

                    var tarea = cliente.PostAsync(API_URL, contenido);
                    tarea.Wait();
                    HttpResponseMessage respuesta = tarea.Result;

                    if (respuesta.IsSuccessStatusCode)
                    {
                        var tareaContenido = respuesta.Content.ReadAsStringAsync();
                        tareaContenido.Wait();
                        string resultado = tareaContenido.Result;

                        dynamic datos = Newtonsoft.Json.JsonConvert.DeserializeObject(resultado);
                        Sesion.Iniciar(datos.usuario.ToString(), datos.rol.ToString());
                        Response.Redirect("~/Default.aspx", false);
                        return true;
                    }
                    else if (respuesta.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        MostrarError("Usuario o contraseña incorrectos.");
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (AggregateException)
            {
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private void AutenticarEnBD(string usuario, string clave)
        {
            try
            {
                string sql = "SELECT usuario, rol FROM usuarios WHERE usuario = @u AND clave = @c";
                var parametros = new SqlParameter[]
                {
                    new SqlParameter("@u", usuario),
                    new SqlParameter("@c", clave)
                };

                DataTable dt = ConexionDB.ConsultarTabla(sql, parametros);

                if (dt.Rows.Count > 0)
                {
                    string rol = dt.Rows[0]["rol"].ToString();
                    Sesion.Iniciar(usuario, rol);
                    Response.Redirect("~/Default.aspx", false);
                }
                else
                {
                    MostrarError("Usuario o contraseña incorrectos.");
                }
            }
            catch (Exception ex)
            {
                MostrarError("Error de conexión: " + ex.Message);
            }
        }

        private void MostrarError(string mensaje)
        {
            pnlError.Visible = true;
            lblError.Text = mensaje;
        }
    }
}