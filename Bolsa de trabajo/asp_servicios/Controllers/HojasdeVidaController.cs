using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class HojasdeVidaController : ControllerBase
    {
        private IHojasdeVidaAplicacion? iHojasdeVidaAplicacion;

        public HojasdeVidaController()
        {
            this.iHojasdeVidaAplicacion = new HojasdeVidaAplicacion();
        }

        [HttpGet]
        public List<HojasdeVida> Consultar()
        {
            if (this.iHojasdeVidaAplicacion == null)
                throw new Exception("No implementado");
            return this.iHojasdeVidaAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public HojasdeVida? ConsultarPorCandidato(int candidatoId)
        {
            if (this.iHojasdeVidaAplicacion == null)
                throw new Exception("No implementado");
            return this.iHojasdeVidaAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{id}")]
        public HojasdeVida ConsultarId(int id)
        {
            if (this.iHojasdeVidaAplicacion == null)
                throw new Exception("No implementado");
            return this.iHojasdeVidaAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public HojasdeVida Guardar(HojasdeVida entidad)
        {
            if (this.iHojasdeVidaAplicacion == null)
                throw new Exception("No implementado");
            return this.iHojasdeVidaAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public HojasdeVida Editar(HojasdeVida entidad)
        {
            if (this.iHojasdeVidaAplicacion == null)
                throw new Exception("No implementado");
            return this.iHojasdeVidaAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iHojasdeVidaAplicacion == null)
                throw new Exception("No implementado");
            this.iHojasdeVidaAplicacion!.Eliminar(id);
        }
    }
}
