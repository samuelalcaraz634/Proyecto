using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ContratosController : ControllerBase
    {
        private IContratosAplicacion? iContratosAplicacion;

        public ContratosController()
        {
            this.iContratosAplicacion = new ContratosAplicacion();
        }

        [HttpGet]
        public List<Contratos> Consultar()
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            return this.iContratosAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Contratos> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            return this.iContratosAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{empresaId}")]
        public List<Contratos> ConsultarPorEmpresa(int empresaId)
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            return this.iContratosAplicacion!.ConsultarPorEmpresa(empresaId);
        }

        [HttpGet("{id}")]
        public Contratos ConsultarId(int id)
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            return this.iContratosAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Contratos Guardar(Contratos entidad)
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            return this.iContratosAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Contratos Editar(Contratos entidad)
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            return this.iContratosAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iContratosAplicacion == null)
                throw new Exception("No implementado");
            this.iContratosAplicacion!.Eliminar(id);
        }
    }
}
