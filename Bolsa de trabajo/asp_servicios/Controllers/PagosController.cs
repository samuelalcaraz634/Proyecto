using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class PagosController : ControllerBase
    {
        private IPagosAplicacion? iPagosAplicacion;

        public PagosController()
        {
            this.iPagosAplicacion = new PagosAplicacion();
        }

        [HttpGet]
        public List<Pagos> Consultar()
        {
            if (this.iPagosAplicacion == null)
                throw new Exception("No implementado");
            return this.iPagosAplicacion!.Consultar();
        }

        [HttpGet("{empresaId}")]
        public List<Pagos> ConsultarPorEmpresa(int empresaId)
        {
            if (this.iPagosAplicacion == null)
                throw new Exception("No implementado");
            return this.iPagosAplicacion!.ConsultarPorEmpresa(empresaId);
        }

        [HttpPost]
        public Pagos Guardar(Pagos entidad)
        {
            if (this.iPagosAplicacion == null)
                throw new Exception("No implementado");
            return this.iPagosAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Pagos Editar(Pagos entidad)
        {
            if (this.iPagosAplicacion == null)
                throw new Exception("No implementado");
            return this.iPagosAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iPagosAplicacion == null)
                throw new Exception("No implementado");
            this.iPagosAplicacion!.Eliminar(id);
        }
    }
}
