using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EstudiosController : ControllerBase
    {
        private IEstudiosAplicacion? iEstudiosAplicacion;

        public EstudiosController()
        {
            this.iEstudiosAplicacion = new EstudiosAplicacion();
        }

        [HttpGet]
        public List<Estudios> Consultar()
        {
            if (this.iEstudiosAplicacion == null)
                throw new Exception("No implementado");
            return this.iEstudiosAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Estudios> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iEstudiosAplicacion == null)
                throw new Exception("No implementado");
            return this.iEstudiosAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{id}")]
        public Estudios ConsultarId(int id)
        {
            if (this.iEstudiosAplicacion == null)
                throw new Exception("No implementado");
            return this.iEstudiosAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Estudios Guardar(Estudios entidad)
        {
            if (this.iEstudiosAplicacion == null)
                throw new Exception("No implementado");
            return this.iEstudiosAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Estudios Editar(Estudios entidad)
        {
            if (this.iEstudiosAplicacion == null)
                throw new Exception("No implementado");
            return this.iEstudiosAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iEstudiosAplicacion == null)
                throw new Exception("No implementado");
            this.iEstudiosAplicacion!.Eliminar(id);
        }
    }
}
