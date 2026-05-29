using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface ICertificacionesAplicacion
    {
        List<Certificaciones> Consultar();
        Certificaciones Guardar(Certificaciones entidad);
        Certificaciones Editar(Certificaciones entidad);
        Certificaciones Eliminar(Certificaciones entidad);
    }
}
