using lib_presentaciones.Implementaciones;
using lib_presentaciones.Interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace asp_presentaciones.Pages
{
    public class EmpresasHTMLModel : PageModel
    {
        private IEmpresasAplicacion? IEmpresasAplicacion;
        [BindProperty] public List<Empresas>? Lista { get; set; }
        [BindProperty] public Empresas? Empresa { get; set; }
        [BindProperty] public bool Borrando { get; set; }

        public EmpresasHTMLModel()
        {
            IEmpresasAplicacion = new EmpresasAplicacion();
        }

        public void OnGet() => OnPostBtRefrescar();

        public void OnPostBtRefrescar()
        {
            try
            {
                if (IEmpresasAplicacion == null) return;
                Lista = IEmpresasAplicacion.Consultar();
                Empresa = null;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtNuevo()
        {
            Empresa = new Empresas { FechaRegistro = DateTime.Today };
            Lista = null;
        }

        public void OnPostBtModificar(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Empresa = Lista!.FirstOrDefault(x => x.Id == data);
                Lista = null;
                Borrando = false;
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtGuardar()
        {
            try
            {
                if (Empresa == null) return;
                if (Empresa.Id == 0)
                    Empresa = IEmpresasAplicacion!.Guardar(Empresa!);
                else
                    Empresa = IEmpresasAplicacion!.Editar(Empresa!);
                if (Empresa.Id == 0) return;
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrar()
        {
            try
            {
                if (Empresa == null) return;
                Empresa = IEmpresasAplicacion!.Eliminar(Empresa!);
                OnPostBtRefrescar();
            }
            catch (Exception ex) { ViewData["Mensaje"] = ex.Message; }
        }

        public void OnPostBtBorrarVal(int data)
        {
            try
            {
                OnPostBtRefrescar();
                Empresa = Lista!.FirstOrDefault(x => x.Id == data);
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
