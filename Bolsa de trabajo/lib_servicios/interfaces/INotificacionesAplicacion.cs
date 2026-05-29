using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface INotificacionesAplicacion
    {
        List<Notificaciones> Consultar();
        List<Notificaciones> ConsultarPorCandidato(int candidatoId);
        Notificaciones ConsultarId(int id);
        Notificaciones Guardar(Notificaciones entidad);
        Notificaciones Editar(Notificaciones entidad);
        void Eliminar(int id);
    }
}
