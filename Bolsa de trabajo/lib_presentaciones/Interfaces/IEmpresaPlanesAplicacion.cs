using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IEmpresaPlanesAplicacion
    {
        List<EmpresaPlanes> Consultar();
        EmpresaPlanes Guardar(EmpresaPlanes entidad);
        EmpresaPlanes Editar(EmpresaPlanes entidad);
        EmpresaPlanes Eliminar(EmpresaPlanes entidad);
    }
}
