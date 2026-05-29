using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CategoriasController : ControllerBase
    {
        private ICategoriasAplicacion? iCategoriasAplicacion;

        public CategoriasController()
        {
            this.iCategoriasAplicacion = new CategoriasAplicacion();
        }

        [HttpGet]
        public List<Categorias> Consultar()
        {
            if (this.iCategoriasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCategoriasAplicacion!.Consultar();
        }

        [HttpGet("{id}")]
        public Categorias ConsultarId(int id)
        {
            if (this.iCategoriasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCategoriasAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Categorias Guardar(Categorias entidad)
        {
            if (this.iCategoriasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCategoriasAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Categorias Editar(Categorias entidad)
        {
            if (this.iCategoriasAplicacion == null)
                throw new Exception("No implementado");
            return this.iCategoriasAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iCategoriasAplicacion == null)
                throw new Exception("No implementado");
            this.iCategoriasAplicacion!.Eliminar(id);
        }
    }
}
