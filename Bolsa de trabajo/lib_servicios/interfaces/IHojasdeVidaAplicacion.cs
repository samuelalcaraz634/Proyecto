using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IHojasdeVidaAplicacion
    {
        List<HojasdeVida> Consultar();
        HojasdeVida? ConsultarPorCandidato(int candidatoId);
        HojasdeVida ConsultarId(int id);
        HojasdeVida Guardar(HojasdeVida entidad);
        HojasdeVida Editar(HojasdeVida entidad);
        void Eliminar(int id);
    }
}
