using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EmpresaPlanesController : ControllerBase
    {
        private IEmpresaPlanesAplicacion? iEmpresaPlanesAplicacion;

        public EmpresaPlanesController()
        {
            this.iEmpresaPlanesAplicacion = new EmpresaPlanesAplicacion();
        }

        [HttpGet]
        public List<EmpresaPlanes> Consultar()
        {
            if (this.iEmpresaPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresaPlanesAplicacion!.Consultar();
        }

        [HttpGet("{empresaId}")]
        public List<EmpresaPlanes> ConsultarPorEmpresa(int empresaId)
        {
            if (this.iEmpresaPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresaPlanesAplicacion!.ConsultarPorEmpresa(empresaId);
        }

        [HttpGet("{id}")]
        public EmpresaPlanes ConsultarId(int id)
        {
            if (this.iEmpresaPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresaPlanesAplicacion!.ConsultarId(id);
        }

        [HttpPost]
        public EmpresaPlanes Guardar(EmpresaPlanes entidad)
        {
            if (this.iEmpresaPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresaPlanesAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public EmpresaPlanes Editar(EmpresaPlanes entidad)
        {
            if (this.iEmpresaPlanesAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresaPlanesAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iEmpresaPlanesAplicacion == null)
                throw new Exception("No implementado");
            this.iEmpresaPlanesAplicacion!.Eliminar(id);
        }
    }
}
