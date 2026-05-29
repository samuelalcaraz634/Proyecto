using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class ReferenciasLaboralesHTMLModel : PageModel
    {
        private IReferenciasLaboralesAplicacion? IReferenciasLaboralesAplicacion;
        [BindProperty] public List<ReferenciasLaborales>? Lista { get; set; }
        [BindProperty] public ReferenciasLaborales? ReferenciaLaboral { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public ReferenciasLaboralesHTMLModel()
        {
            IReferenciasLaboralesAplicacion = new ReferenciasLaboralesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IReferenciasLaboralesAplicacion == null) return;
                Lista = IReferenciasLaboralesAplicacion.Consultar();
                ReferenciaLaboral = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            ReferenciaLaboral = new ReferenciasLaborales();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                ReferenciaLaboral = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (ReferenciaLaboral == null) return;
                if (ReferenciaLaboral.Id == 0)
                    ReferenciaLaboral = IReferenciasLaboralesAplicacion!.Guardar(ReferenciaLaboral!);
                else
                    ReferenciaLaboral = IReferenciasLaboralesAplicacion!.Editar(ReferenciaLaboral!);
                if (ReferenciaLaboral.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (ReferenciaLaboral == null) return;
                ReferenciaLaboral = IReferenciasLaboralesAplicacion!.Eliminar(ReferenciaLaboral!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                ReferenciaLaboral = Lista!.FirstOrDefault(x => x.Id == data);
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
