using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ExperienciasController : ControllerBase
    {
        private IExperienciasAplicacion? iExperienciasAplicacion;

        public ExperienciasController()
        {
            this.iExperienciasAplicacion = new ExperienciasAplicacion();
        }

        [HttpGet]
        public List<Experiencias> Consultar()
        {
            if (this.iExperienciasAplicacion == null)
                throw new Exception("No implementado");
            return this.iExperienciasAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Experiencias> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iExperienciasAplicacion == null)
                throw new Exception("No implementado");
            return this.iExperienciasAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{id}")]
        public Experiencias ConsultarId(int id)
        {
            if (this.iExperienciasAplicacion == null)
                throw new Exception("No implementado");
            return this.iExperienciasAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Experiencias Guardar(Experiencias entidad)
        {
            if (this.iExperienciasAplicacion == null)
                throw new Exception("No implementado");
            return this.iExperienciasAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Experiencias Editar(Experiencias entidad)
        {
            if (this.iExperienciasAplicacion == null)
                throw new Exception("No implementado");
            return this.iExperienciasAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iExperienciasAplicacion == null)
                throw new Exception("No implementado");
            this.iExperienciasAplicacion!.Eliminar(id);
        }
    }
}
