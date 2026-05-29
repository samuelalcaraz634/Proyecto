using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IUsuariosAplicacion
    {
        List<Usuarios> Consultar();
        Usuarios Guardar(Usuarios entidad);
        Usuarios Editar(Usuarios entidad);
        Usuarios Eliminar(Usuarios entidad);
    }
}
