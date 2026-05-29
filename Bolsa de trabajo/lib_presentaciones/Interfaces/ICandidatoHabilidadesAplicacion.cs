using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface ICandidatoHabilidadesAplicacion
    {
        List<CandidatoHabilidades> Consultar();
        CandidatoHabilidades Guardar(CandidatoHabilidades entidad);
        CandidatoHabilidades Editar(CandidatoHabilidades entidad);
        CandidatoHabilidades Eliminar(CandidatoHabilidades entidad);
    }
}
