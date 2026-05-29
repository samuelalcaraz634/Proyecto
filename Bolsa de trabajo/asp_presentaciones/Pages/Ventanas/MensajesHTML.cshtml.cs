using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class MensajesHTMLModel : PageModel
    {
        private IMensajesAplicacion? IMensajesAplicacion;
        [BindProperty] public List<Mensajes>? Lista { get; set; }
        [BindProperty] public Mensajes? Mensaje { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public MensajesHTMLModel()
        {
            IMensajesAplicacion = new MensajesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IMensajesAplicacion == null) return;
                Lista = IMensajesAplicacion.Consultar();
                Mensaje = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Mensaje = new Mensajes { Fecha = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Mensaje = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Mensaje == null) return;
                if (Mensaje.Id == 0)
                    Mensaje = IMensajesAplicacion!.Guardar(Mensaje!);
                else
                    Mensaje = IMensajesAplicacion!.Editar(Mensaje!);
                if (Mensaje.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Mensaje == null) return;
                Mensaje = IMensajesAplicacion!.Eliminar(Mensaje!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Mensaje = Lista!.FirstOrDefault(x => x.Id == data);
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
