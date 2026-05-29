using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CandidatoIdiomasController : ControllerBase
    {
        private ICandidatoIdiomasAplicacion? iCandidatoIdiomasAplicacion;

        public CandidatoIdiomasController()
        {
            this.iCandidatoIdiomasAplicacion = new CandidatoIdiomasAplicacion();
        }

        [HttpGet]
        public List<CandidatoIdiomas> Consultar()
        {
            if (this.iCandidatoIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoIdiomasAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<CandidatoIdiomas> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iCandidatoIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoIdiomasAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpPost]
        public CandidatoIdiomas Guardar(CandidatoIdiomas entidad)
        {
            if (this.iCandidatoIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoIdiomasAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public CandidatoIdiomas Editar(CandidatoIdiomas entidad)
        {
            if (this.iCandidatoIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatoIdiomasAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iCandidatoIdiomasAplicacion == null)
                throw new Exception("No implementado");
            this.iCandidatoIdiomasAplicacion!.Eliminar(id);
        }
    }
}
