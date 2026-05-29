using lib_servicios.modelos;

namespace lib_servicios.interfaces
{
    public interface IVacantesAplicacion
    {
        List<Vacantes> Consultar();
        List<Vacantes> ConsultarPorEmpresa(int empresaId);
        List<Vacantes> ConsultarPorCategoria(int categoriaId);
        Vacantes ConsultarId(int id);
        Vacantes Guardar(Vacantes entidad);
        Vacantes Editar(Vacantes entidad);
        void Eliminar(int id);
    }
}
