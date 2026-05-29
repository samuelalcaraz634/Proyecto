using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface ICandidatoIdiomasAplicacion
    {
        List<CandidatoIdiomas> Consultar();
        List<CandidatoIdiomas> ConsultarPorCandidato(int candidatoId);
        CandidatoIdiomas Guardar(CandidatoIdiomas entidad);
        CandidatoIdiomas Editar(CandidatoIdiomas entidad);
        void Eliminar(int id);
    }
}
