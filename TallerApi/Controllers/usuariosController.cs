using Conector;
using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace TallerApi.Controllers
{
    public class usuariosController : ApiController
    {
        // POST: api/usuarios/login
        [HttpPost]
        [Route("api/usuarios/login")]
        public HttpResponseMessage Login([FromBody] usuarios credenciales)
        {
            HttpResponseMessage respuesta = null;
            try
            {
                using (BibliotecaAnalfabetaEntities1 db = new BibliotecaAnalfabetaEntities1())
                {
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;

                    usuarios usuario = db.usuarios
                        .Where(u => u.usuario == credenciales.usuario
                                 && u.clave == credenciales.clave)
                        .FirstOrDefault();

                    if (usuario == null)
                    {
                        respuesta = Request.CreateResponse(HttpStatusCode.Unauthorized,
                            "Usuario o clave incorrectos.");
                        return respuesta;
                    }

                    var resultado = new
                    {
                        usuario = usuario.usuario,
                        rol = usuario.rol
                    };

                    respuesta = Request.CreateResponse(HttpStatusCode.OK, resultado);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        // GET: api/usuarios
        public HttpResponseMessage Get()
        {
            HttpResponseMessage respuesta = null;
            try
            {
                using (BibliotecaAnalfabetaEntities1 db = new BibliotecaAnalfabetaEntities1())
                {
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;

                    var lista = db.usuarios.Select(u => new
                    {
                        u.usuario,
                        u.rol,
                    }).ToList();

                    respuesta = Request.CreateResponse(HttpStatusCode.OK, lista);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        // POST: api/usuarios
        public HttpResponseMessage Post([FromBody] usuarios nuevo)
        {
            HttpResponseMessage respuesta = null;
            try
            {
                using (BibliotecaAnalfabetaEntities1 db = new BibliotecaAnalfabetaEntities1())
                {
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;

                    if (db.usuarios.Any(u => u.usuario == nuevo.usuario))
                    {
                        respuesta = Request.CreateResponse(HttpStatusCode.BadRequest,
                            "Ya existe un usuario con ese nombre.");
                        return respuesta;
                    }

                    db.Entry(nuevo).State = EntityState.Added;
                    int resultado = db.SaveChanges();

                    respuesta = Request.CreateResponse(HttpStatusCode.OK,
                        "Usuario creado correctamente.");
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }

        // DELETE: api/usuarios/{id}
        public HttpResponseMessage Delete(string id)
        {
            HttpResponseMessage respuesta = null;
            try
            {
                using (BibliotecaAnalfabetaEntities1 db = new BibliotecaAnalfabetaEntities1())
                {
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;

                    usuarios usuario = db.usuarios.Find(id);
                    if (usuario == null)
                    {
                        respuesta = Request.CreateResponse(HttpStatusCode.NotFound,
                            "Usuario no encontrado.");
                        return respuesta;
                    }

                    db.Entry(usuario).State = EntityState.Deleted;
                    int resultado = db.SaveChanges();
                    respuesta = Request.CreateResponse(HttpStatusCode.OK, resultado);
                }
            }
            catch (Exception ex)
            {
                respuesta = Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
            return respuesta;
        }
    }
}