using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EntrevistasController : ControllerBase
    {
        private IEntrevistasAplicacion? iEntrevistasAplicacion;

        public EntrevistasController()
        {
            this.iEntrevistasAplicacion = new EntrevistasAplicacion();
        }

        [HttpGet]
        public List<Entrevistas> Consultar()
        {
            if (this.iEntrevistasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEntrevistasAplicacion!.Consultar();
        }

        [HttpGet("{postulacionId}")]
        public List<Entrevistas> ConsultarPorPostulacion(int postulacionId)
        {
            if (this.iEntrevistasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEntrevistasAplicacion!.ConsultarPorPostulacion(postulacionId);
        }

        [HttpGet("{id}")]
        public Entrevistas ConsultarId(int id)
        {
            if (this.iEntrevistasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEntrevistasAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Entrevistas Guardar(Entrevistas entidad)
        {
            if (this.iEntrevistasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEntrevistasAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Entrevistas Editar(Entrevistas entidad)
        {
            if (this.iEntrevistasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEntrevistasAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iEntrevistasAplicacion == null)
                throw new Exception("No implementado");
            this.iEntrevistasAplicacion!.Eliminar(id);
        }
    }
}
