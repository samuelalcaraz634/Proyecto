using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IExperienciasAplicacion
    {
        List<Experiencias> Consultar();
        Experiencias Guardar(Experiencias entidad);
        Experiencias Editar(Experiencias entidad);
        Experiencias Eliminar(Experiencias entidad);
    }
}
