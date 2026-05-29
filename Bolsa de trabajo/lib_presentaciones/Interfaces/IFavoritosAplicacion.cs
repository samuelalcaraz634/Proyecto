using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IFavoritosAplicacion
    {
        List<Favoritos> Consultar();
        Favoritos Guardar(Favoritos entidad);
        Favoritos Eliminar(Favoritos entidad);
    }
}
