using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IPostulacionesAplicacion
    {
        List<Postulaciones> Consultar();
        List<Postulaciones> ConsultarPorVacante(int vacanteId);
        List<Postulaciones> ConsultarPorCandidato(int candidatoId);
        Postulaciones ConsultarId(int id);
        Postulaciones Guardar(Postulaciones entidad);
        Postulaciones Editar(Postulaciones entidad);
        void Eliminar(int id);
    }
}
