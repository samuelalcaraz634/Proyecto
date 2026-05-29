using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PostulacionesController : ControllerBase
    {
        private IPostulacionesAplicacion? iPostulacionesAplicacion;

        public PostulacionesController()
        {
            this.iPostulacionesAplicacion = new PostulacionesAplicacion();
        }

        [HttpGet]
        public List<Postulaciones> Consultar()
        {
            if (this.iPostulacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPostulacionesAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Postulaciones> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iPostulacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPostulacionesAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{vacanteId}")]
        public List<Postulaciones> ConsultarPorVacante(int vacanteId)
        {
            if (this.iPostulacionesAplicacion == null)
                throw new Exception("No implementado");

            return this.iPostulacionesAplicacion!.ConsultarPorVacante(vacanteId);
        }

        [HttpPost]
        public Postulaciones Guardar(Postulaciones entidad)
        {
            if (this.iPostulacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPostulacionesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Postulaciones Editar(Postulaciones entidad)
        {
            if (this.iPostulacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPostulacionesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iPostulacionesAplicacion == null)
                throw new Exception("No implementado");
            this.iPostulacionesAplicacion!.Eliminar(id);
        }
    }
}
