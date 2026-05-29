using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IReferenciasLaboralesAplicacion
    {
        List<ReferenciasLaborales> Consultar();
        List<ReferenciasLaborales> ConsultarPorCandidato(int candidatoId);
        ReferenciasLaborales ConsultarId(int id);
        ReferenciasLaborales Guardar(ReferenciasLaborales entidad);
        ReferenciasLaborales Editar(ReferenciasLaborales entidad);
        void Eliminar(int id);
    }
}
