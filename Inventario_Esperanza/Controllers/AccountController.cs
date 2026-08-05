using System.Linq;
using System.Web.Mvc;
using Inventario_Esperanza.Models;

namespace Inventario_Esperanza.Controllers
{
    public class AccountController : Controller
    {
        private Model1 db = new Model1();

        // Muestra pantalla de Login
        public ActionResult Login()
        {
            return View();
        }

        // Procesamiento de datos del Login al dar clic en Ingresar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginInicio model)
        {
            if (ModelState.IsValid)
            {
                // Verificamos con la propiedad Usuario1 y Contrasena
                var user = db.Usuarios.FirstOrDefault(u =>
                    u.NombreUsuario == model.Usuario
                    && u.Contrasena == model.Contrasena);

                if (user != null)
                {
                    // Inicia sesión guardando al usuario
                    Session["UsuarioLogueado"] = user;
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ViewBag.Error = "Usuario o contraseña incorrectos.";
                }
            }

            return View(model);
        }

        // Cerrar sesión
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}