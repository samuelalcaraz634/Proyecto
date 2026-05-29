using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IPlanesAplicacion
    {
        List<Planes> Consultar();
        Planes Guardar(Planes entidad);
        Planes Editar(Planes entidad);
        Planes Eliminar(Planes entidad);
    }
}
