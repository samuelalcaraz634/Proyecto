using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IMensajesAplicacion
    {
        List<Mensajes> Consultar();
        List<Mensajes> ConsultarPorEmpresa(int empresaId);
        List<Mensajes> ConsultarPorCandidato(int candidatoId);
        Mensajes ConsultarId(int id);
        Mensajes Guardar(Mensajes entidad);
        void Eliminar(int id);
        Mensajes Editar(Mensajes entidad);
    }
}
