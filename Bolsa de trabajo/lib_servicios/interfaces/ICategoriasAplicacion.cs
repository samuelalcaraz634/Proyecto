using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface ICategoriasAplicacion
    {
        List<Categorias> Consultar();
        Categorias ConsultarId(int id);
        Categorias Guardar(Categorias entidad);
        Categorias Editar(Categorias entidad);
        void Eliminar(int id);
    }
}
