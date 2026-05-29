using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class HabilidadesHTMLModel : PageModel
    {
        private IHabilidadesAplicacion? IHabilidadesAplicacion;
        [BindProperty] public List<Habilidades>? Lista { get; set; }
        [BindProperty] public Habilidades? Habilidad { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public HabilidadesHTMLModel()
        {
            IHabilidadesAplicacion = new HabilidadesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IHabilidadesAplicacion == null) return;
                Lista = IHabilidadesAplicacion.Consultar();
                Habilidad = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Habilidad = new Habilidades();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Habilidad = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Habilidad == null) return;
                if (Habilidad.Id == 0)
                    Habilidad = IHabilidadesAplicacion!.Guardar(Habilidad!);
                else
                    Habilidad = IHabilidadesAplicacion!.Editar(Habilidad!);
                if (Habilidad.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Habilidad == null) return;
                Habilidad = IHabilidadesAplicacion!.Eliminar(Habilidad!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Habilidad = Lista!.FirstOrDefault(x => x.Id == data);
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
