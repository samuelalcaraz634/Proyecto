using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IHabilidadesAplicacion
    {
        List<Habilidades> Consultar();
        Habilidades Guardar(Habilidades entidad);
        Habilidades Editar(Habilidades entidad);
        Habilidades Eliminar(Habilidades entidad);
    }
}
