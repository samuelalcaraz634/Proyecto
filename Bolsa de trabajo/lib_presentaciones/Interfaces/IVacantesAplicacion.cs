using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IVacantesAplicacion
    {
        List<Vacantes> Consultar();
        Vacantes Guardar(Vacantes entidad);
        Vacantes Editar(Vacantes entidad);
        Vacantes Eliminar(Vacantes entidad);
    }
}
