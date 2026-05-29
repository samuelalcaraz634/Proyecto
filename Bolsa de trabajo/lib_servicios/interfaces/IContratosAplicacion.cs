using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IContratosAplicacion
    {
        List<Contratos> Consultar();
        List<Contratos> ConsultarPorCandidato(int candidatoId);
        List<Contratos> ConsultarPorEmpresa(int empresaId);
        Contratos ConsultarId(int id);
        Contratos Guardar(Contratos entidad);
        Contratos Editar(Contratos entidad);
        void Eliminar(int id);
    }
}
