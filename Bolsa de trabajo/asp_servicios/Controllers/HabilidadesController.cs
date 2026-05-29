using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HabilidadesController : ControllerBase
    {
        private IHabilidadesAplicacion? iHabilidadesAplicacion;

        public HabilidadesController()
        {
            this.iHabilidadesAplicacion = new HabilidadesAplicacion();
        }

        [HttpGet]
        public List<Habilidades> Consultar()
        {
            if (this.iHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iHabilidadesAplicacion!.Consultar();
        }

        [HttpPost]
        public Habilidades Guardar(Habilidades entidad)
        {
            if (this.iHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iHabilidadesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Habilidades Editar(Habilidades entidad)
        {
            if (this.iHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            return this.iHabilidadesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iHabilidadesAplicacion == null)
                throw new Exception("No implementado");
            this.iHabilidadesAplicacion!.Eliminar(id);
        }
    }
}
