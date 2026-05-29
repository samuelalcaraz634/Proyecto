using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class CandidatosHTMLModel : PageModel
    {
        private ICandidatosAplicacion? ICandidatosAplicacion;
        [BindProperty] public List<Candidatos>? Lista { get; set; }
        [BindProperty] public Candidatos? Candidato { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public CandidatosHTMLModel()
        {
            ICandidatosAplicacion = new CandidatosAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (ICandidatosAplicacion == null) return;
                Lista = ICandidatosAplicacion.Consultar();
                Candidato = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Candidato = new Candidatos { FechaNacimiento = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Candidato = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Candidato == null) return;
                if (Candidato.Id == 0)
                    Candidato = ICandidatosAplicacion!.Guardar(Candidato!);
                else
                    Candidato = ICandidatosAplicacion!.Editar(Candidato!);
                if (Candidato.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Candidato == null) return;
                Candidato = ICandidatosAplicacion!.Eliminar(Candidato!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Candidato = Lista!.FirstOrDefault(x => x.Id == data);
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