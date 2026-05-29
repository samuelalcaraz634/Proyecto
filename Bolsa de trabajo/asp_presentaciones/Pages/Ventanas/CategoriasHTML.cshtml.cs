using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class CategoriasHTMLModel : PageModel
    {
        private ICategoriasAplicacion? ICategoriasAplicacion;
        [BindProperty] public List<Categorias>? Lista { get; set; }
        [BindProperty] public Categorias? Categoria { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public CategoriasHTMLModel()
        {
            ICategoriasAplicacion = new CategoriasAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (ICategoriasAplicacion == null) return;
                Lista = ICategoriasAplicacion.Consultar();
                Categoria = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Categoria = new Categorias();
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Categoria = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Categoria == null) return;
                if (Categoria.Id == 0)
                    Categoria = ICategoriasAplicacion!.Guardar(Categoria!);
                else
                    Categoria = ICategoriasAplicacion!.Editar(Categoria!);
                if (Categoria.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Categoria == null) return;
                Categoria = ICategoriasAplicacion!.Eliminar(Categoria!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Categoria = Lista!.FirstOrDefault(x => x.Id == data);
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
