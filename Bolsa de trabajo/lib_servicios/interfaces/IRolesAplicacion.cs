using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IRolesAplicacion
    {
        List<Roles> Consultar();
        Roles ConsultarId(int id);
        Roles Guardar(Roles entidad);
        Roles Editar(Roles entidad);
        void Eliminar(int id);
    }
}
