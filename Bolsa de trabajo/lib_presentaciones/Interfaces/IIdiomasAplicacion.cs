using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IIdiomasAplicacion
    {
        List<Idiomas> Consultar();
        Idiomas Guardar(Idiomas entidad);
        Idiomas Editar(Idiomas entidad);
        Idiomas Eliminar(Idiomas entidad);
    }
}
