using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CandidatosController : ControllerBase
    {
        private ICandidatosAplicacion? iCandidatosAplicacion;

        public CandidatosController()
        {
            this.iCandidatosAplicacion = new CandidatosAplicacion();
        }

        [HttpGet]
        public List<Candidatos> Consultar()
        {
            if (this.iCandidatosAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatosAplicacion.Consultar();
        }

        // ✅ FIX 6: Agregar ConsultarId (lo llama Candidatos.cs y Candidato.cs)
        [HttpGet("{id}")]
        public Candidatos ConsultarId(int id)
        {
            if (this.iCandidatosAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatosAplicacion.ConsultarId(id);
        }

        [HttpPost]
        public Candidatos Guardar(Candidatos entidad)
        {
            if (this.iCandidatosAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatosAplicacion.Guardar(entidad);
        }

        [HttpPut]
        public Candidatos Editar(Candidatos entidad)
        {
            if (this.iCandidatosAplicacion == null)
                throw new Exception("No implementado");
            return this.iCandidatosAplicacion.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iCandidatosAplicacion == null)
                throw new Exception("No implementado");
            this.iCandidatosAplicacion.Eliminar(id);
        }
    }
}
