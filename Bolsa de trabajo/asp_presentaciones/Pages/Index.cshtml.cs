using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class IndexModel : PageModel
    {
        public bool EstaLogueado = false;
        [BindProperty] public string? Email { get; set; }
        [BindProperty] public string? Contraseña { get; set; }

        public void OnGet()
        {
            var variable_session = HttpContext.Session.GetString("Usuario");
            if (!String.IsNullOrEmpty(variable_session))
            {
                Email = variable_session;
                EstaLogueado = true;
                return;
            }
        }

        public void OnPostBtClean()
        {
            try
            {
                Email = string.Empty;
                Contraseña = string.Empty;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtEnter()
        {
            try
            {
                if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Contraseña))
                {
                    ViewData["Mensaje"] = "Debes ingresar usuario y contraseña.";
                    OnPostBtClean();
                    return;
                }

                // Validar contra la clase Usuarios
                IUsuariosAplicacion iUsuarios = new UsuariosAplicacion();
                List<Usuarios> lista = iUsuarios.Consultar();

                var usuario = lista.FirstOrDefault(u =>
                    u.Usuario == Email &&
                    u.Clave == Contraseña &&
                    u.Estado == "Activo");

                if (usuario == null)
                {
                    ViewData["Mensaje"] = "Usuario o contraseña incorrectos, o cuenta inactiva.";
                    OnPostBtClean();
                    return;
                }

                // Guardar sesión
                HttpContext.Session.SetString("Usuario", usuario.Usuario!);
                HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                HttpContext.Session.SetInt32("UsuarioRol", usuario.Rol);

                EstaLogueado = true;
                Email = usuario.Usuario;
                OnPostBtClean();
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }

        public void OnPostBtClose()
        {
            try
            {
                HttpContext.Session.Clear();
                HttpContext.Response.Redirect("/");
                EstaLogueado = false;
            }
            catch (Exception ex)
            {
                ViewData["Mensaje"] = ex.Message;
            }
        }
    }
}
