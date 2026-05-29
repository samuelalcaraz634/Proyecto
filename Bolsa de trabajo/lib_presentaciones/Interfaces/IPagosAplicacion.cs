using lib_servicios.modelos;

namespace lib_presentaciones.Interfaces
{
    public interface IPagosAplicacion
    {
        List<Pagos> Consultar();
        Pagos Guardar(Pagos entidad);
        Pagos Editar(Pagos entidad);
        Pagos Eliminar(Pagos entidad);
    }
}
