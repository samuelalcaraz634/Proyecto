using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class ReportesHTMLModel : PageModel
    {
        private IReportesAplicacion? IReportesAplicacion;
        [BindProperty] public List<Reportes>? Lista { get; set; }
        [BindProperty] public Reportes? Reporte { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public ReportesHTMLModel()
        {
            IReportesAplicacion = new ReportesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IReportesAplicacion == null) return;
                Lista = IReportesAplicacion.Consultar();
                Reporte = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Reporte = new Reportes { FechaGeneracion = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Reporte = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Reporte == null) return;
                if (Reporte.Id == 0)
                    Reporte = IReportesAplicacion!.Guardar(Reporte!);
                else
                    Reporte = IReportesAplicacion!.Editar(Reporte!);
                if (Reporte.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Reporte == null) return;
                Reporte = IReportesAplicacion!.Eliminar(Reporte!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Reporte = Lista!.FirstOrDefault(x => x.Id == data);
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
