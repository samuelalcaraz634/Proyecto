using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface ICertificacionesAplicacion
    {
        List<Certificaciones> Consultar();
        List<Certificaciones> ConsultarPorCandidato(int candidatoId);
        Certificaciones ConsultarId(int id);
        Certificaciones Guardar(Certificaciones entidad);
        Certificaciones Editar(Certificaciones entidad);
        void Eliminar(int id);
    }
}
