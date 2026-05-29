using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class HojasdeVidaHTMLModel : PageModel
    {
        private IHojasdeVidaAplicacion? IHojasdeVidaAplicacion;
        [BindProperty] public List<HojasdeVida>? Lista { get; set; }
        [BindProperty] public HojasdeVida? HojaDeVida { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public HojasdeVidaHTMLModel()
        {
            IHojasdeVidaAplicacion = new HojasdeVidaAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IHojasdeVidaAplicacion == null) return;
                Lista = IHojasdeVidaAplicacion.Consultar();
                HojaDeVida = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            HojaDeVida = new HojasdeVida { FechaRegistro = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                HojaDeVida = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (HojaDeVida == null) return;
                if (HojaDeVida.Id == 0)
                    HojaDeVida = IHojasdeVidaAplicacion!.Guardar(HojaDeVida!);
                else
                    HojaDeVida = IHojasdeVidaAplicacion!.Editar(HojaDeVida!);
                if (HojaDeVida.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (HojaDeVida == null) return;
                HojaDeVida = IHojasdeVidaAplicacion!.Eliminar(HojaDeVida!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                HojaDeVida = Lista!.FirstOrDefault(x => x.Id == data);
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
