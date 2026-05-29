using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ReportesController : ControllerBase
    {
        private IReportesAplicacion? iReportesAplicacion;

        public ReportesController()
        {
            this.iReportesAplicacion = new ReportesAplicacion();
        }

        [HttpGet]
        public List<Reportes> Consultar()
        {
            if (this.iReportesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReportesAplicacion!.Consultar();
        }


        [HttpPost]
        public Reportes Guardar(Reportes entidad)
        {
            if (this.iReportesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReportesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Reportes Editar(Reportes entidad)
        {
            if (this.iReportesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReportesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iReportesAplicacion == null)
                throw new Exception("No implementado");
            this.iReportesAplicacion!.Eliminar(id);
        }
    }
}
