using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IReportesAplicacion
    {
        List<Reportes> Consultar();
        Reportes Guardar(Reportes entidad);
        Reportes Editar(Reportes entidad);
        Reportes Eliminar(Reportes entidad);
    }
}
