using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IReferenciasLaboralesAplicacion
    {
        List<ReferenciasLaborales> Consultar();
        ReferenciasLaborales Guardar(ReferenciasLaborales entidad);
        ReferenciasLaborales Editar(ReferenciasLaborales entidad);
        ReferenciasLaborales Eliminar(ReferenciasLaborales entidad);
    }
}
