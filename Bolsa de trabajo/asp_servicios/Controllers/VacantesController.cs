using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class VacantesController : ControllerBase
    {
        private IVacantesAplicacion? iVacantesAplicacion;

        public VacantesController()
        {
            this.iVacantesAplicacion = new VacantesAplicacion();
        }

        [HttpGet]
        public List<Vacantes> Consultar()
        {
            if (this.iVacantesAplicacion == null)
                throw new Exception("No implementado");
            return this.iVacantesAplicacion!.Consultar();
        }

        [HttpGet("{empresaId}")]
        public List<Vacantes> ConsultarPorEmpresa(int empresaId)
        {
            if (this.iVacantesAplicacion == null)
                throw new Exception("No implementado");
            return this.iVacantesAplicacion!.ConsultarPorEmpresa(empresaId);
        }

        [HttpPost]
        public Vacantes Guardar(Vacantes entidad)
        {
            if (this.iVacantesAplicacion == null)
                throw new Exception("No implementado");
            return this.iVacantesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Vacantes Editar(Vacantes entidad)
        {
            if (this.iVacantesAplicacion == null)
                throw new Exception("No implementado");
            return this.iVacantesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iVacantesAplicacion == null)
                throw new Exception("No implementado");
            this.iVacantesAplicacion!.Eliminar(id);
        }
    }
}
