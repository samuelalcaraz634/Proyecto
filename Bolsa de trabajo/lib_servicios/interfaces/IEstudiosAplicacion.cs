using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IEstudiosAplicacion
    {
        List<Estudios> Consultar();
        List<Estudios> ConsultarPorCandidato(int candidatoId);
        Estudios ConsultarId(int id);
        Estudios Guardar(Estudios entidad);
        Estudios Editar(Estudios entidad);
        void Eliminar(int id);
    }
}
