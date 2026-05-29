using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IEntrevistasAplicacion
    {
        List<Entrevistas> Consultar();
        List<Entrevistas> ConsultarPorPostulacion(int postulacionId);
        Entrevistas ConsultarId(int id);
        Entrevistas Guardar(Entrevistas entidad);
        Entrevistas Editar(Entrevistas entidad);
        void Eliminar(int id);
    }
}
