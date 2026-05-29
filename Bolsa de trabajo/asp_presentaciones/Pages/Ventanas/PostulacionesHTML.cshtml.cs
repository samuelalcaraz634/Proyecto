using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class PostulacionesHTMLModel : PageModel
    {
        private IPostulacionesAplicacion? IPostulacionesAplicacion;
        [BindProperty] public List<Postulaciones>? Lista { get; set; }
        [BindProperty] public Postulaciones? Postulacion { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public PostulacionesHTMLModel()
        {
            IPostulacionesAplicacion = new PostulacionesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IPostulacionesAplicacion == null) return;
                Lista = IPostulacionesAplicacion.Consultar();
                Postulacion = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Postulacion = new Postulaciones { FechaPostulacion = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Postulacion = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Postulacion == null) return;
                if (Postulacion.Id == 0)
                    Postulacion = IPostulacionesAplicacion!.Guardar(Postulacion!);
                else
                    Postulacion = IPostulacionesAplicacion!.Editar(Postulacion!);
                if (Postulacion.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Postulacion == null) return;
                Postulacion = IPostulacionesAplicacion!.Eliminar(Postulacion!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Postulacion = Lista!.FirstOrDefault(x => x.Id == data);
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
