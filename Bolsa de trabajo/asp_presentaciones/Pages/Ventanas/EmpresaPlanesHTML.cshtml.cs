using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class EmpresaPlanesHTMLModel : PageModel
    {
        private IEmpresaPlanesAplicacion? IEmpresaPlanesAplicacion;
        [BindProperty] public List<EmpresaPlanes>? Lista { get; set; }
        [BindProperty] public EmpresaPlanes? EmpresaPlan { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public EmpresaPlanesHTMLModel()
        {
            IEmpresaPlanesAplicacion = new EmpresaPlanesAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IEmpresaPlanesAplicacion == null) return;
                Lista = IEmpresaPlanesAplicacion.Consultar();
                EmpresaPlan = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            EmpresaPlan = new EmpresaPlanes { FechaInicio = DateTime.Today, FechaFin = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                EmpresaPlan = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (EmpresaPlan == null) return;
                if (EmpresaPlan.Id == 0)
                    EmpresaPlan = IEmpresaPlanesAplicacion!.Guardar(EmpresaPlan!);
                else
                    EmpresaPlan = IEmpresaPlanesAplicacion!.Editar(EmpresaPlan!);
                if (EmpresaPlan.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (EmpresaPlan == null) return;
                EmpresaPlan = IEmpresaPlanesAplicacion!.Eliminar(EmpresaPlan!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                EmpresaPlan = Lista!.FirstOrDefault(x => x.Id == data);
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
