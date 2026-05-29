using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IExperienciasAplicacion
    {
        List<Experiencias> Consultar();
        List<Experiencias> ConsultarPorCandidato(int candidatoId);
        Experiencias ConsultarId(int id);
        Experiencias Guardar(Experiencias entidad);
        Experiencias Editar(Experiencias entidad);
        void Eliminar(int id);
    }
}
