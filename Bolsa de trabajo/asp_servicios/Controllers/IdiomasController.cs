using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class IdiomasController : ControllerBase
    {
        private IIdiomasAplicacion? iIdiomasAplicacion;

        public IdiomasController()
        {
            this.iIdiomasAplicacion = new IdiomasAplicacion();
        }

        [HttpGet]
        public List<Idiomas> Consultar()
        {
            if (this.iIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iIdiomasAplicacion!.Consultar();
        }

        [HttpPost]
        public Idiomas Guardar(Idiomas entidad)
        {
            if (this.iIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iIdiomasAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Idiomas Editar(Idiomas entidad)
        {
            if (this.iIdiomasAplicacion == null)
                throw new Exception("No implementado");
            return this.iIdiomasAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iIdiomasAplicacion == null)
                throw new Exception("No implementado");
            this.iIdiomasAplicacion!.Eliminar(id);
        }
    }
}
