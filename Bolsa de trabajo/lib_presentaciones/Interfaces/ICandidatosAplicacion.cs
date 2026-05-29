using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface ICandidatosAplicacion
    {
        List<Candidatos> Consultar();
        Candidatos Guardar(Candidatos entidad);
        Candidatos Editar(Candidatos entidad);
        Candidatos Eliminar(Candidatos entidad);
    }
}
