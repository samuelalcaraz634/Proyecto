using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IEstudiosAplicacion
    {
        List<Estudios> Consultar();
        Estudios Guardar(Estudios entidad);
        Estudios Editar(Estudios entidad);
        Estudios Eliminar(Estudios entidad);
    }
}
