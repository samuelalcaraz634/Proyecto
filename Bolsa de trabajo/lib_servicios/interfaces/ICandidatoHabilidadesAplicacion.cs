using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface ICandidatoHabilidadesAplicacion
    {
        List<CandidatoHabilidades> Consultar();
        List<CandidatoHabilidades> ConsultarPorCandidato(int candidatoId);
        CandidatoHabilidades Guardar(CandidatoHabilidades entidad);
        CandidatoHabilidades Editar(CandidatoHabilidades entidad);
        void Eliminar(int id);
    }
}
