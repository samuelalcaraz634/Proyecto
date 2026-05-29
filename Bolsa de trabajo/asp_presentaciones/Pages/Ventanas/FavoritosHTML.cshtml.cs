using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class FavoritosHTMLModel : PageModel
    {
        private IFavoritosAplicacion? IFavoritosAplicacion;
        [BindProperty] public List<Favoritos>? Lista { get; set; }
        [BindProperty] public Favoritos? Favorito { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public FavoritosHTMLModel()
        {
            IFavoritosAplicacion = new FavoritosAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IFavoritosAplicacion == null) return;
                Lista = IFavoritosAplicacion.Consultar();
                Favorito = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Favorito = new Favoritos { Fecha = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Favorito = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Favorito == null) return;
                if (Favorito.Id == 0)
                    Favorito = IFavoritosAplicacion!.Guardar(Favorito!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Favorito == null) return;
                Favorito = IFavoritosAplicacion!.Eliminar(Favorito!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Favorito = Lista!.FirstOrDefault(x => x.Id == data);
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
