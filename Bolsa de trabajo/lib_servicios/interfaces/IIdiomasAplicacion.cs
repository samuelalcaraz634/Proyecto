using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IIdiomasAplicacion
    {
        List<Idiomas> Consultar();
        Idiomas ConsultarId(int id);
        Idiomas Guardar(Idiomas entidad);
        Idiomas Editar(Idiomas entidad);
        void Eliminar(int id);
    }
}
