using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class CertificacionesHTMLModel : PageModel
    {
        private ICertificacionesAplicacion? ICertificacionesAplicacion;
        [BindProperty] public List<Certificaciones>? Lista { get; set; }
        [BindProperty] public Certificaciones? Certificacion { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public CertificacionesHTMLModel()
        {
            ICertificacionesAplicacion = new CertificacionesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (ICertificacionesAplicacion == null) return;
                Lista = ICertificacionesAplicacion.Consultar();
                Certificacion = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Certificacion = new Certificaciones { FechaCertificacion = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Certificacion = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Certificacion == null) return;
                if (Certificacion.Id == 0)
                    Certificacion = ICertificacionesAplicacion!.Guardar(Certificacion!);
                else
                    Certificacion = ICertificacionesAplicacion!.Editar(Certificacion!);
                if (Certificacion.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Certificacion == null) return;
                Certificacion = ICertificacionesAplicacion!.Eliminar(Certificacion!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Certificacion = Lista!.FirstOrDefault(x => x.Id == data);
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
