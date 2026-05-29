using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IFavoritosAplicacion
    {
        List<Favoritos> Consultar();
        List<Favoritos> ConsultarPorCandidato(int candidatoId);
        Favoritos ConsultarId(int id);
        Favoritos Guardar(Favoritos entidad);
        void Eliminar(int id);
    }
}
