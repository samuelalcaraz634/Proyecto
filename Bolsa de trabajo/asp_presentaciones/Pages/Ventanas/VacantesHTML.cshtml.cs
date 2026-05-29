using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class VacantesHTMLModel : PageModel
    {
        private IVacantesAplicacion? IVacantesAplicacion;
        [BindProperty] public List<Vacantes>? Lista { get; set; }
        [BindProperty] public Vacantes? Vacante { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public VacantesHTMLModel()
        {
            IVacantesAplicacion = new VacantesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IVacantesAplicacion == null) return;
                Lista = IVacantesAplicacion.Consultar();
                Vacante = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Vacante = new Vacantes { FechaPublicacion = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Vacante = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Vacante == null) return;
                if (Vacante.Id == 0)
                    Vacante = IVacantesAplicacion!.Guardar(Vacante!);
                else
                    Vacante = IVacantesAplicacion!.Editar(Vacante!);
                if (Vacante.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Vacante == null) return;
                Vacante = IVacantesAplicacion!.Eliminar(Vacante!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Vacante = Lista!.FirstOrDefault(x => x.Id == data);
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
