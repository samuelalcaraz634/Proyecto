using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IMensajesAplicacion
    {
        List<Mensajes> Consultar();
        Mensajes Guardar(Mensajes entidad);
        Mensajes Editar(Mensajes entidad);
        Mensajes Eliminar(Mensajes entidad);
    }
}
