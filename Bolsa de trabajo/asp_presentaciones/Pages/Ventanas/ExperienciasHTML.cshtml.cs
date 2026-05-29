using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class ExperienciasHTMLModel : PageModel
    {
        private IExperienciasAplicacion? IExperienciasAplicacion;
        [BindProperty] public List<Experiencias>? Lista { get; set; }
        [BindProperty] public Experiencias? Experiencia { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public ExperienciasHTMLModel()
        {
            IExperienciasAplicacion = new ExperienciasAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IExperienciasAplicacion == null) return;
                Lista = IExperienciasAplicacion.Consultar();
                Experiencia = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Experiencia = new Experiencias { FechaInicio = DateTime.Today, FechaFin = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Experiencia = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Experiencia == null) return;
                if (Experiencia.Id == 0)
                    Experiencia = IExperienciasAplicacion!.Guardar(Experiencia!);
                else
                    Experiencia = IExperienciasAplicacion!.Editar(Experiencia!);
                if (Experiencia.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Experiencia == null) return;
                Experiencia = IExperienciasAplicacion!.Eliminar(Experiencia!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Experiencia = Lista!.FirstOrDefault(x => x.Id == data);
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
