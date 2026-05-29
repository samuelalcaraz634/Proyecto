using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface INotificacionesAplicacion
    {
        List<Notificaciones> Consultar();
        Notificaciones Guardar(Notificaciones entidad);
        Notificaciones Editar(Notificaciones entidad);
        Notificaciones Eliminar(Notificaciones entidad);
    }
}
