using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class IdiomasHTMLModel : PageModel
    {
        private IIdiomasAplicacion? IIdiomasAplicacion;
        [BindProperty] public List<Idiomas>? Lista { get; set; }
        [BindProperty] public Idiomas? Idioma { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public IdiomasHTMLModel()
        {
            IIdiomasAplicacion = new IdiomasAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IIdiomasAplicacion == null) return;
                Lista = IIdiomasAplicacion.Consultar();
                Idioma = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Idioma = new Idiomas();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Idioma = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Idioma == null) return;
                if (Idioma.Id == 0)
                    Idioma = IIdiomasAplicacion!.Guardar(Idioma!);
                else
                    Idioma = IIdiomasAplicacion!.Editar(Idioma!);
                if (Idioma.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Idioma == null) return;
                Idioma = IIdiomasAplicacion!.Eliminar(Idioma!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Idioma = Lista!.FirstOrDefault(x => x.Id == data);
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
