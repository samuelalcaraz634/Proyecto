using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IEmpresaPlanesAplicacion
    {
        List<EmpresaPlanes> Consultar();
        List<EmpresaPlanes> ConsultarPorEmpresa(int empresaId);
        EmpresaPlanes ConsultarId(int id);
        EmpresaPlanes Guardar(EmpresaPlanes entidad);
        EmpresaPlanes Editar(EmpresaPlanes entidad);
        void Eliminar(int id);
    }
}
