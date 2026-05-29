using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class UsuariosController : ControllerBase
    {
        private IUsuariosAplicacion? IUsuariosAplicacion;

        public UsuariosController()
        {
            this.IUsuariosAplicacion = new UsuariosAplicacion();
        }

        [HttpGet]
        public List<Usuarios> Consultar()
        {
            if (this.IUsuariosAplicacion == null)
                throw new Exception("No implementado");
            return this.IUsuariosAplicacion.Consultar();
        }

        [HttpGet("{id}")]
        public Usuarios ConsultarId(int id)
        {
            if (this.IUsuariosAplicacion == null)
                throw new Exception("No implementado");
            return this.IUsuariosAplicacion.ConsultarId(id);
        }

        [HttpPost]
        public Usuarios Guardar(Usuarios entidad)
        {
            if (this.IUsuariosAplicacion == null)
                throw new Exception("No implementado");
            return this.IUsuariosAplicacion.Guardar(entidad);
        }

        [HttpPut]
        public Usuarios Editar(Usuarios entidad)
        {
            if (this.IUsuariosAplicacion == null)
                throw new Exception("No implementado");
            return this.IUsuariosAplicacion.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.IUsuariosAplicacion == null)
                throw new Exception("No implementado");
            this.IUsuariosAplicacion.Eliminar(id);
        }
    }
}
