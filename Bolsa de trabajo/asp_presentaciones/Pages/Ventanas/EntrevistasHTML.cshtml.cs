using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class EntrevistasHTMLModel : PageModel
    {
        private IEntrevistasAplicacion? IEntrevistasAplicacion;
        [BindProperty] public List<Entrevistas>? Lista { get; set; }
        [BindProperty] public Entrevistas? Entrevista { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public EntrevistasHTMLModel()
        {
            IEntrevistasAplicacion = new EntrevistasAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IEntrevistasAplicacion == null) return;
                Lista = IEntrevistasAplicacion.Consultar();
                Entrevista = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Entrevista = new Entrevistas { Fecha = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Entrevista = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Entrevista == null) return;
                if (Entrevista.Id == 0)
                    Entrevista = IEntrevistasAplicacion!.Guardar(Entrevista!);
                else
                    Entrevista = IEntrevistasAplicacion!.Editar(Entrevista!);
                if (Entrevista.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Entrevista == null) return;
                Entrevista = IEntrevistasAplicacion!.Eliminar(Entrevista!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Entrevista = Lista!.FirstOrDefault(x => x.Id == data);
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
