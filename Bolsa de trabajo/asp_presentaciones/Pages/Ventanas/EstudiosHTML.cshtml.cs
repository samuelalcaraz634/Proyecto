using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class EstudiosHTMLModel : PageModel
    {
        private IEstudiosAplicacion? IEstudiosAplicacion;
        [BindProperty] public List<Estudios>? Lista { get; set; }
        [BindProperty] public Estudios? Estudio { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public EstudiosHTMLModel()
        {
            IEstudiosAplicacion = new EstudiosAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IEstudiosAplicacion == null) return;
                Lista = IEstudiosAplicacion.Consultar();
                Estudio = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Estudio = new Estudios { FechaGraduacion = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Estudio = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Estudio == null) return;
                if (Estudio.Id == 0)
                    Estudio = IEstudiosAplicacion!.Guardar(Estudio!);
                else
                    Estudio = IEstudiosAplicacion!.Editar(Estudio!);
                if (Estudio.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Estudio == null) return;
                Estudio = IEstudiosAplicacion!.Eliminar(Estudio!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Estudio = Lista!.FirstOrDefault(x => x.Id == data);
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
