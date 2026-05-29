using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PlanesController : ControllerBase
    {
        private IPlanesAplicacion? iPlanesAplicacion;

        public PlanesController()
        {
            this.iPlanesAplicacion = new PlanesAplicacion();
        }

        [HttpGet]
        public List<Planes> Consultar()
        {
            if (this.iPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPlanesAplicacion!.Consultar();
        }

        [HttpPost]
        public Planes Guardar(Planes entidad)
        {
            if (this.iPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPlanesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Planes Editar(Planes entidad)
        {
            if (this.iPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iPlanesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iPlanesAplicacion == null)
                throw new Exception("No implementado");
            this.iPlanesAplicacion!.Eliminar(id);
        }
    }
}
