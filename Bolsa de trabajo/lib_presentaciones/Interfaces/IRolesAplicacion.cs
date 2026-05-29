using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IRolesAplicacion
    {
        List<Roles> Consultar();
        Roles Guardar(Roles entidad);
        Roles Editar(Roles entidad);
        Roles Eliminar(Roles entidad);
    }
}
