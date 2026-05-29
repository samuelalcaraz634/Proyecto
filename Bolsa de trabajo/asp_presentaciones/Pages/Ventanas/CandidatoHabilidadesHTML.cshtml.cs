using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class CandidatoHabilidadesHTMLModel : PageModel
    {
        private ICandidatoHabilidadesAplicacion? ICandidatoHabilidadesAplicacion;
        [BindProperty] public List<CandidatoHabilidades>? Lista { get; set; }
        [BindProperty] public CandidatoHabilidades? CandidatoHabilidad { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public CandidatoHabilidadesHTMLModel()
        {
            ICandidatoHabilidadesAplicacion = new CandidatoHabilidadesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (ICandidatoHabilidadesAplicacion == null) return;
                Lista = ICandidatoHabilidadesAplicacion.Consultar();
                CandidatoHabilidad = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            CandidatoHabilidad = new CandidatoHabilidades();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                CandidatoHabilidad = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (CandidatoHabilidad == null) return;
                if (CandidatoHabilidad.Id == 0)
                    CandidatoHabilidad = ICandidatoHabilidadesAplicacion!.Guardar(CandidatoHabilidad!);
                else
                    CandidatoHabilidad = ICandidatoHabilidadesAplicacion!.Editar(CandidatoHabilidad!);
                if (CandidatoHabilidad.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (CandidatoHabilidad == null) return;
                CandidatoHabilidad = ICandidatoHabilidadesAplicacion!.Eliminar(CandidatoHabilidad!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                CandidatoHabilidad = Lista!.FirstOrDefault(x => x.Id == data);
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
