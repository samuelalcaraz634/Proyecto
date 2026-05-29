using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IUsuariosAplicacion
    {
        List<Usuarios> Consultar();
        Usuarios ConsultarId(int id);
        Usuarios Guardar(Usuarios entidad);
        Usuarios Editar(Usuarios entidad);
        void Eliminar(int id);
    }
}
