using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class RolesController : ControllerBase
    {
        private IRolesAplicacion? iRolesAplicacion;

        public RolesController()
        {
            this.iRolesAplicacion = new RolesAplicacion();
        }

        [HttpGet]
        public List<Roles> Consultar()
        {
            if (this.iRolesAplicacion == null)
                throw new Exception("No implementado");
            return this.iRolesAplicacion.Consultar();
        }

        [HttpGet("{id}")]
        public Roles ConsultarId(int id)
        {
            if (this.iRolesAplicacion == null)
                throw new Exception("No implementado");
            return this.iRolesAplicacion.ConsultarId(id);
        }

        [HttpPost]
        public Roles Guardar(Roles entidad)
        {
            if (this.iRolesAplicacion == null)
                throw new Exception("No implementado");
            return this.iRolesAplicacion.Guardar(entidad);
        }

        [HttpPut]
        public Roles Editar(Roles entidad)
        {
            if (this.iRolesAplicacion == null)
                throw new Exception("No implementado");
            return this.iRolesAplicacion.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iRolesAplicacion == null)
                throw new Exception("No implementado");
            this.iRolesAplicacion.Eliminar(id);
        }
    }
}
