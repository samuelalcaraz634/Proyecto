using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface ICandidatosAplicacion
    {
        List<Candidatos> Consultar();
        Candidatos ConsultarId(int id);
        Candidatos Guardar(Candidatos entidad);
        Candidatos Editar(Candidatos entidad);
        void Eliminar(int id);
    }
}
