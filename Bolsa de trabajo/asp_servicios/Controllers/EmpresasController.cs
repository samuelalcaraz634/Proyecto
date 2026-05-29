using lib_servicios.implementaciones;
using lib_servicios.interfaces;
using lib_servicios.modelos;
using Microsoft.AspNetCore.Mvc;

namespace asp_servicios.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class EmpresasController : ControllerBase
    {
        private IEmpresasAplicacion? iEmpresasAplicacion;

        public EmpresasController()
        {
            this.iEmpresasAplicacion = new EmpresasAplicacion();
        }

        [HttpGet]
        public List<Empresas> Consultar()
        {
            if (this.iEmpresasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresasAplicacion!.Consultar();
        }

        [HttpPost]
        public Empresas Guardar(Empresas entidad)
        {
            if (this.iEmpresasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresasAplicacion!.Guardar(entidad);
        }

        [HttpPut]
        public Empresas Editar(Empresas entidad)
        {
            if (this.iEmpresasAplicacion == null)
                throw new Exception("No implementado");
            return this.iEmpresasAplicacion!.Editar(entidad);
        }

        [HttpDelete("{id}")]
        public void Eliminar(int id)
        {
            if (this.iEmpresasAplicacion == null)
                throw new Exception("No implementado");
            this.iEmpresasAplicacion!.Eliminar(id);
        }
    }
}
