using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class CandidatoIdiomasHTMLModel : PageModel
    {
        private ICandidatoIdiomasAplicacion? ICandidatoIdiomasAplicacion;
        [BindProperty] public List<CandidatoIdiomas>? Lista { get; set; }
        [BindProperty] public CandidatoIdiomas? CandidatoIdioma { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public CandidatoIdiomasHTMLModel()
        {
            ICandidatoIdiomasAplicacion = new CandidatoIdiomasAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (ICandidatoIdiomasAplicacion == null) return;
                Lista = ICandidatoIdiomasAplicacion.Consultar();
                CandidatoIdioma = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            CandidatoIdioma = new CandidatoIdiomas();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                CandidatoIdioma = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (CandidatoIdioma == null) return;
                if (CandidatoIdioma.Id == 0)
                    CandidatoIdioma = ICandidatoIdiomasAplicacion!.Guardar(CandidatoIdioma!);
                else
                    CandidatoIdioma = ICandidatoIdiomasAplicacion!.Editar(CandidatoIdioma!);
                if (CandidatoIdioma.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (CandidatoIdioma == null) return;
                CandidatoIdioma = ICandidatoIdiomasAplicacion!.Eliminar(CandidatoIdioma!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                CandidatoIdioma = Lista!.FirstOrDefault(x => x.Id == data);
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
