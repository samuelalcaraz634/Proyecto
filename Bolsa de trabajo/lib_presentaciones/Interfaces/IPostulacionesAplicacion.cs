using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IPostulacionesAplicacion
    {
        List<Postulaciones> Consultar();
        Postulaciones Guardar(Postulaciones entidad);
        Postulaciones Editar(Postulaciones entidad);
        Postulaciones Eliminar(Postulaciones entidad);
    }
}
