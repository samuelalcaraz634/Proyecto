using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface ICandidatoIdiomasAplicacion
    {
        List<CandidatoIdiomas> Consultar();
        CandidatoIdiomas Guardar(CandidatoIdiomas entidad);
        CandidatoIdiomas Editar(CandidatoIdiomas entidad);
        CandidatoIdiomas Eliminar(CandidatoIdiomas entidad);
    }
}
