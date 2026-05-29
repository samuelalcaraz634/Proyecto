using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class NotificacionesHTMLModel : PageModel
    {
        private INotificacionesAplicacion? INotificacionesAplicacion;
        [BindProperty] public List<Notificaciones>? Lista { get; set; }
        [BindProperty] public Notificaciones? Notificacion { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public NotificacionesHTMLModel()
        {
            INotificacionesAplicacion = new NotificacionesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (INotificacionesAplicacion == null) return;
                Lista = INotificacionesAplicacion.Consultar();
                Notificacion = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Notificacion = new Notificaciones { Fecha = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Notificacion = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Notificacion == null) return;
                if (Notificacion.Id == 0)
                    Notificacion = INotificacionesAplicacion!.Guardar(Notificacion!);
                else
                    Notificacion = INotificacionesAplicacion!.Editar(Notificacion!);
                if (Notificacion.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Notificacion == null) return;
                Notificacion = INotificacionesAplicacion!.Eliminar(Notificacion!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Notificacion = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = true;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtCerrar()
        {
            OnPostBtRefrescar();
            Borrando = false;
        }
    }
}
