using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class NotificacionesController : ControllerBase
    {
        private INotificacionesAplicacion? iNotificacionesAplicacion;

        public NotificacionesController()
        {
            this.iNotificacionesAplicacion = new NotificacionesAplicacion();
        }

        [HttpGet]
        public List<Notificaciones> Consultar()
        {
            if (this.iNotificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iNotificacionesAplicacion!.Consultar();
        }

        [HttpPost]
        public Notificaciones Guardar(Notificaciones entidad)
        {
            if (this.iNotificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iNotificacionesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Notificaciones Editar(Notificaciones entidad)
        {
            if (this.iNotificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iNotificacionesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iNotificacionesAplicacion == null)
                throw new Exception("No implementado");
            this.iNotificacionesAplicacion!.Eliminar(id);
        }
    }
}
