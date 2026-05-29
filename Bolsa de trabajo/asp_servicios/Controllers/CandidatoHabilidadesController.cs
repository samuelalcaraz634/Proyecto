using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CandidatoHabilidadesController : ControllerBase
    {
        private ICandidatoHabilidadesAplicacion? iCandidatoHabilidadesAplicacion;

        public CandidatoHabilidadesController()
        {
            this.iCandidatoHabilidadesAplicacion = new CandidatoHabilidadesAplicacion();
        }

        [HttpGet]
        public List<CandidatoHabilidades> Consultar()
        {
            if (this.iCandidatoHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoHabilidadesAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<CandidatoHabilidades> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iCandidatoHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoHabilidadesAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpPost]
        public CandidatoHabilidades Guardar(CandidatoHabilidades entidad)
        {
            if (this.iCandidatoHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoHabilidadesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public CandidatoHabilidades Editar(CandidatoHabilidades entidad)
        {
            if (this.iCandidatoHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoHabilidadesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iCandidatoHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            this.iCandidatoHabilidadesAplicacion!.Eliminar(id);
        }
    }
}
