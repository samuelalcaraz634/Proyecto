using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IEmpresasAplicacion
    {
        List<Empresas> Consultar();
        Empresas Guardar(Empresas entidad);
        Empresas Editar(Empresas entidad);
        Empresas Eliminar(Empresas entidad);
    }
}
