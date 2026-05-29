using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class PlanesHTMLModel : PageModel
    {
        private IPlanesAplicacion? IPlanesAplicacion;
        [BindProperty] public List<Planes>? Lista { get; set; }
        [BindProperty] public Planes? Plan { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public PlanesHTMLModel()
        {
            IPlanesAplicacion = new PlanesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IPlanesAplicacion == null) return;
                Lista = IPlanesAplicacion.Consultar();
                Plan = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Plan = new Planes();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Plan = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Plan == null) return;
                if (Plan.Id == 0)
                    Plan = IPlanesAplicacion!.Guardar(Plan!);
                else
                    Plan = IPlanesAplicacion!.Editar(Plan!);
                if (Plan.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Plan == null) return;
                Plan = IPlanesAplicacion!.Eliminar(Plan!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Plan = Lista!.FirstOrDefault(x => x.Id == data);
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
