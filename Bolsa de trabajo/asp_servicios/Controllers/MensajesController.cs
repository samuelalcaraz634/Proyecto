using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class MensajesController : ControllerBase
    {
        private IMensajesAplicacion? iMensajesAplicacion;

        public MensajesController()
        {
            this.iMensajesAplicacion = new MensajesAplicacion();
        }

        [HttpGet]
        public List<Mensajes> Consultar()
        {
            if (this.iMensajesAplicacion == null)
                throw new Exception("No implementado");
            return this.iMensajesAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Mensajes> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iMensajesAplicacion == null)
                throw new Exception("No implementado");
            return this.iMensajesAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpPost]
        public Mensajes Guardar(Mensajes entidad)
        {
            if (this.iMensajesAplicacion == null)
                throw new Exception("No implementado");
            return this.iMensajesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Mensajes Editar(Mensajes entidad)
        {
            if (this.iMensajesAplicacion == null)
                throw new Exception("No implementado");
            return this.iMensajesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iMensajesAplicacion == null)
                throw new Exception("No implementado");
            this.iMensajesAplicacion!.Eliminar(id);
        }
    }
}
