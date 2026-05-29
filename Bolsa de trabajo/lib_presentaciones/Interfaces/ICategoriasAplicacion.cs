using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface ICategoriasAplicacion
    {
        List<Categorias> Consultar();
        Categorias Guardar(Categorias entidad);
        Categorias Editar(Categorias entidad);
        Categorias Eliminar(Categorias entidad);
    }
}
