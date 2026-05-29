using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IEmpresasAplicacion
    {
        List<Empresas> Consultar();
        Empresas ConsultarId(int id);
        Empresas Guardar(Empresas entidad);
        Empresas Editar(Empresas entidad);
        void Eliminar(int id);
    }
}
