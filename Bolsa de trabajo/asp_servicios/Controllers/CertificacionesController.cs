using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class CertificacionesController : ControllerBase
    {
        private ICertificacionesAplicacion? iCertificacionesAplicacion;

        public CertificacionesController()
        {
            this.iCertificacionesAplicacion = new CertificacionesAplicacion();
        }

        [HttpGet]
        public List<Certificaciones> Consultar()
        {
            if (this.iCertificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCertificacionesAplicacion!.Consultar();
        }

        [HttpGet("{candidatoId}")]
        public List<Certificaciones> ConsultarPorCandidato(int candidatoId)
        {
            if (this.iCertificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCertificacionesAplicacion!.ConsultarPorCandidato(candidatoId);
        }

        [HttpGet("{id}")]
        public Certificaciones ConsultarId(int id)
        {
            if (this.iCertificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCertificacionesAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public Certificaciones Guardar(Certificaciones entidad)
        {
            if (this.iCertificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCertificacionesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Certificaciones Editar(Certificaciones entidad)
        {
            if (this.iCertificacionesAplicacion == null)
                throw new Exception("No implementado");
            return this.iCertificacionesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iCertificacionesAplicacion == null)
                throw new Exception("No implementado");
            this.iCertificacionesAplicacion!.Eliminar(id);
        }
    }
}
