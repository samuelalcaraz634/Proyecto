using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ReferenciasLaboralesController : ControllerBase
    {
        private IReferenciasLaboralesAplicacion? iReferenciasLaboralesAplicacion;

        public ReferenciasLaboralesController()
        {
            this.iReferenciasLaboralesAplicacion = new ReferenciasLaboralesAplicacion();
        }

        [HttpGet]
        public List<ReferenciasLaborales> Consultar()
        {
            if (this.iReferenciasLaboralesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReferenciasLaboralesAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<ReferenciasLaborales> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iReferenciasLaboralesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReferenciasLaboralesAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpPost]
        public ReferenciasLaborales Guardar(ReferenciasLaborales entidad)
        {
            if (this.iReferenciasLaboralesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReferenciasLaboralesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public ReferenciasLaborales Editar(ReferenciasLaborales entidad)
        {
            if (this.iReferenciasLaboralesAplicacion == null)
                throw new Exception("No implementado");
            return this.iReferenciasLaboralesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iReferenciasLaboralesAplicacion == null)
                throw new Exception("No implementado");
            this.iReferenciasLaboralesAplicacion!.Eliminar(id);
        }
    }
}
